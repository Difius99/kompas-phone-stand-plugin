namespace PhoneStandPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using Model;
    using Wrapper;

    /// <summary>
    /// Принимает размеры подставки, показывает ошибки ввода и запускает
    /// построение модели.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Значения и состояние проверки параметров, отображаемых на
        /// форме.
        /// </summary>
        private readonly PhoneHolderParameters _parameters =
            new PhoneHolderParameters();

        /// <summary>
        /// Построитель детали по параметрам, введённым на форме.
        /// </summary>
        private readonly PhoneHolderBuilder _builder =
            new PhoneHolderBuilder();

        /// <summary>
        /// Поля ввода и их подписи для каждого типа параметра.
        /// </summary>
        private readonly Dictionary<ParameterType, (
            TextBox Input, Label Caption)> _parameterControls;

        /// <summary>
        /// Создаёт форму и заполняет поля начальными значениями параметров
        /// держателя.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            _parameterControls =
                new Dictionary<ParameterType, (
                    TextBox Input, Label Caption)>
            {
                { ParameterType.Length, (lengthTextBox, lengthLabel) },
                { ParameterType.Width, (widthTextBox, widthLabel) },
                { ParameterType.Height, (heightTextBox, heightLabel) },
                { ParameterType.Angle, (angleTextBox, angleLabel) },
                { ParameterType.GrooveDepth, (depthTextBox, depthLabel) },
                { ParameterType.GrooveWidth, (grooveWidthTextBox, grooveWidthLabel) },
                { ParameterType.FilletRadius, (radiusTextBox, radiusLabel) },
            };

            foreach (var pair in _parameterControls)
            {
                pair.Value.Input.Text = _parameters.GetValue(pair.Key)
                    .ToString(CultureInfo.CurrentCulture);
            }
        }

        /// <summary>
        /// Разбирает число с точкой или запятой в качестве десятичного
        /// разделителя.
        /// </summary>
        /// <param name="text">Текст из поля ввода.</param>
        /// <param name="value">
        /// Распознанное число или ноль при ошибке разбора.
        /// </param>
        /// <returns>Истина, если удалось прочитать число.</returns>
        private static bool TryParse(string text, out double value)
        {
            return double.TryParse(
                text.Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

        /// <summary>
        /// Передаёт введённое значение в модель и обновляет сведения об
        /// ошибках на форме.
        /// </summary>
        /// <param name="sender">Элемент формы, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void ParameterTextBox_TextChanged(
            object sender, EventArgs e)
        {
            if (_parameterControls == null)
            {
                return;
            }

            var textBox = (TextBox)sender;
            ParameterType type =
                _parameterControls.First(
                    pair => pair.Value.Input == textBox).Key;

            double value =
                TryParse(
                    textBox.Text, out double parsed) ? parsed : double.NaN;
            _parameters.SetValue(type, value);

            UpdateValidationState();
        }

        /// <summary>
        /// Меняет доступность радиуса и пересчитывает ошибки.
        /// </summary>
        /// <param name="sender">Флажок скругления.</param>
        /// <param name="e">Данные события.</param>
        private void FilletCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _parameters.FilletEnabled = filletCheckBox.Checked;
            UpdateValidationState();
        }

        /// <summary>
        /// Запускает построение держателя и сообщает пользователю
        /// результат.
        /// </summary>
        /// <param name="sender">Элемент формы, вызвавший событие.</param>
        /// <param name="e">Данные события.</param>
        private void BuildButton_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _builder.Build(_parameters);
                statusLabel.Text = "Модель построена.";
            }
            catch (Exception exception)
                when (
                    exception is COMException
                        || exception is InvalidOperationException)
            {
                statusLabel.Text = "Построение не выполнено.";
                MessageBox.Show(
                    "Не удалось построить модель в КОМПАС-3D: " +
                        $"{exception.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Обновляет подсветку полей, подсказки, пределы глубины и
        /// доступность кнопки
        /// построения.
        /// </summary>
        private void UpdateValidationState()
        {
            radiusLabel.Enabled = radiusTextBox.Enabled = radiusRangeLabel.Enabled =
                _parameters.FilletEnabled;
            radiusRangeLabel.Text = $"мм (1–{_parameters.MaxFilletRadius})";
            grooveWidthRangeLabel.Text = $"мм (6–{_parameters.MaxGrooveWidth:0.##})";
            depthRangeLabel.Text = string.Format(
                CultureInfo.CurrentCulture,
                "мм ({0:0.##}–{1:0.##})",
                _parameters.MinGrooveDepth,
                _parameters.MaxGrooveDepth);

            foreach (var pair in _parameterControls)
            {
                string error = _parameters.GetError(pair.Key);
                pair.Value.Input.BackColor = error.Length == 0
                    ? SystemColors.Window : Color.LightCoral;
                toolTip.SetToolTip(pair.Value.Input, error);
            }

            List<string> errors = GetErrorMessages();
            buildButton.Enabled = _parameters.IsValid;
            //TODO: switch-case
            if (errors.Count == 0)
            {
                statusLabel.Text = string.Empty;
            }
            else if (errors.Count == 1)
            {
                statusLabel.Text = errors[0];
            }
            else
            {
                statusLabel.Text = $"Ошибок: {errors.Count}."
                    + " Наведите курсор на красное поле.";
            }
        }

        /// <summary>
        /// Собирает ошибки ввода с подписями соответствующих полей формы.
        /// </summary>
        /// <returns>Список сообщений для полей с ошибками.</returns>
        private List<string> GetErrorMessages()
        {
            var messages = new List<string>();
            foreach (var pair in _parameterControls)
            {
                string error = _parameters.GetError(pair.Key);
                if (error.Length > 0)
                {
                    messages.Add($"{pair.Value.Caption.Text}: {error}");
                }
            }

            return messages;
        }
    }
}

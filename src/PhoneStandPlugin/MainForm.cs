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
    /// Главное окно плагина: ввод параметров держателя и запуск построения.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Цвет поля ввода с некорректным значением.
        /// </summary>
        private static readonly Color ErrorColor = Color.LightCoral;

        /// <summary>
        /// Названия параметров для сообщений в строке состояния.
        /// </summary>
        private static readonly Dictionary<ParameterType, string> ParameterNames =
            new Dictionary<ParameterType, string>
            {
                { ParameterType.Length, "Длина основания (L)" },
                { ParameterType.Width, "Ширина основания (W)" },
                { ParameterType.Height, "Высота держателя (H)" },
                { ParameterType.Angle, "Угол наклона (α)" },
                { ParameterType.GrooveDepth, "Глубина канавки (d)" },
            };

        /// <summary>
        /// Параметры держателя.
        /// </summary>
        private readonly PhoneHolderParameters _parameters = new PhoneHolderParameters();

        /// <summary>
        /// Построитель модели держателя.
        /// </summary>
        private readonly PhoneHolderBuilder _builder =
            new PhoneHolderBuilder(new KompasWrapper());

        /// <summary>
        /// Поля ввода, сопоставленные с параметрами.
        /// </summary>
        private readonly Dictionary<ParameterType, TextBox> _textBoxes;

        /// <summary>
        /// Ошибки ввода, не позволившие записать значение в параметры.
        /// </summary>
        private readonly Dictionary<ParameterType, string> _inputErrors =
            new Dictionary<ParameterType, string>();

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            _textBoxes = new Dictionary<ParameterType, TextBox>
            {
                { ParameterType.Length, lengthTextBox },
                { ParameterType.Width, widthTextBox },
                { ParameterType.Height, heightTextBox },
                { ParameterType.Angle, angleTextBox },
                { ParameterType.GrooveDepth, depthTextBox },
            };

            foreach (var pair in _textBoxes)
            {
                pair.Value.Text = _parameters.GetValue(pair.Key)
                    .ToString(CultureInfo.CurrentCulture);
            }
        }

        /// <summary>
        /// Преобразует введенный текст в число, допуская точку и запятую.
        /// </summary>
        /// <param name="text">Введенный текст.</param>
        /// <param name="value">Полученное число.</param>
        /// <returns>True, если преобразование выполнено.</returns>
        private static bool TryParse(string text, out double value)
        {
            return double.TryParse(
                text.Replace(',', '.'),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

        /// <summary>
        /// Проверяет и сохраняет значение при изменении текста в поле ввода.
        /// </summary>
        /// <param name="sender">Поле ввода.</param>
        /// <param name="e">Аргументы события.</param>
        private void ParameterTextBox_TextChanged(object sender, EventArgs e)
        {
            // Событие возникает при заполнении полей до создания словаря.
            if (_textBoxes == null)
            {
                return;
            }

            var textBox = (TextBox)sender;
            ParameterType type = _textBoxes.First(pair => pair.Value == textBox).Key;

            _inputErrors.Remove(type);
            if (TryParse(textBox.Text, out double value))
            {
                try
                {
                    _parameters.SetValue(type, value);
                }
                catch (ArgumentException exception)
                {
                    _inputErrors[type] = exception.Message;
                }
            }
            else
            {
                _inputErrors[type] = "Введите число.";
            }

            UpdateValidationState();
        }

        /// <summary>
        /// Запускает построение модели в КОМПАС-3D.
        /// </summary>
        /// <param name="sender">Кнопка «Построить».</param>
        /// <param name="e">Аргументы события.</param>
        private void BuildButton_Click(object sender, EventArgs e)
        {
            if (_inputErrors.Count > 0 || !_parameters.IsValid)
            {
                MessageBox.Show(
                    "Модель не может быть построена: исправьте параметры, выделенные красным.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                _builder.Build(_parameters);
                statusLabel.Text = "Модель построена.";
            }
            catch (Exception exception)
                when (exception is COMException || exception is InvalidOperationException)
            {
                MessageBox.Show(
                    $"Не удалось построить модель в КОМПАС-3D: {exception.Message}",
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
        /// Обновляет диапазон глубины канавки, подсветку полей,
        /// всплывающие подсказки и строку состояния.
        /// </summary>
        private void UpdateValidationState()
        {
            depthRangeLabel.Text = string.Format(
                CultureInfo.CurrentCulture,
                "мм ({0:0.##}–{1:0.##})",
                _parameters.MinGrooveDepth,
                _parameters.MaxGrooveDepth);

            string firstError = string.Empty;
            foreach (var pair in _textBoxes)
            {
                string error = GetError(pair.Key);
                pair.Value.BackColor = error.Length == 0 ? SystemColors.Window : ErrorColor;
                toolTip.SetToolTip(pair.Value, error);

                if (firstError.Length == 0 && error.Length > 0)
                {
                    firstError = $"{ParameterNames[pair.Key]}: {error}";
                }
            }

            statusLabel.Text = firstError;
        }

        /// <summary>
        /// Возвращает текст ошибки параметра или пустую строку.
        /// </summary>
        /// <param name="type">Тип параметра.</param>
        /// <returns>Текст ошибки.</returns>
        private string GetError(ParameterType type)
        {
            if (_inputErrors.TryGetValue(type, out string error))
            {
                return error;
            }

            return type == ParameterType.GrooveDepth
                ? _parameters.GrooveDepthError
                : string.Empty;
        }
    }
}

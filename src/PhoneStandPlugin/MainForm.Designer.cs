namespace PhoneStandPlugin
{
    partial class MainForm
    {
        /// <summary>
        /// Контейнер компонентов, освобождаемых при закрытии формы.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождает ресурсы формы и её компонентов.
        /// </summary>
        /// <param name="disposing">
        /// Истина, если требуется освободить управляемые ресурсы.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Создаёт элементы формы, задаёт их свойства и подключает
        /// обработчики событий.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lengthLabel = new System.Windows.Forms.Label();
            this.widthLabel = new System.Windows.Forms.Label();
            this.heightLabel = new System.Windows.Forms.Label();
            this.angleLabel = new System.Windows.Forms.Label();
            this.depthLabel = new System.Windows.Forms.Label();
            this.lengthTextBox = new System.Windows.Forms.TextBox();
            this.widthTextBox = new System.Windows.Forms.TextBox();
            this.heightTextBox = new System.Windows.Forms.TextBox();
            this.angleTextBox = new System.Windows.Forms.TextBox();
            this.depthTextBox = new System.Windows.Forms.TextBox();
            this.lengthRangeLabel = new System.Windows.Forms.Label();
            this.widthRangeLabel = new System.Windows.Forms.Label();
            this.heightRangeLabel = new System.Windows.Forms.Label();
            this.angleRangeLabel = new System.Windows.Forms.Label();
            this.depthRangeLabel = new System.Windows.Forms.Label();
            this.buildButton = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // lengthLabel
            //
            this.lengthLabel.AutoSize = true;
            this.lengthLabel.Location = new System.Drawing.Point(20, 30);
            this.lengthLabel.Name = "lengthLabel";
            this.lengthLabel.Size = new System.Drawing.Size(112, 13);
            this.lengthLabel.TabIndex = 0;
            this.lengthLabel.Text = "Длина основания (L)";
            //
            // widthLabel
            //
            this.widthLabel.AutoSize = true;
            this.widthLabel.Location = new System.Drawing.Point(20, 62);
            this.widthLabel.Name = "widthLabel";
            this.widthLabel.Size = new System.Drawing.Size(123, 13);
            this.widthLabel.TabIndex = 2;
            this.widthLabel.Text = "Ширина основания (W)";
            //
            // heightLabel
            //
            this.heightLabel.AutoSize = true;
            this.heightLabel.Location = new System.Drawing.Point(20, 94);
            this.heightLabel.Name = "heightLabel";
            this.heightLabel.Size = new System.Drawing.Size(120, 13);
            this.heightLabel.TabIndex = 4;
            this.heightLabel.Text = "Высота держателя (H)";
            //
            // angleLabel
            //
            this.angleLabel.AutoSize = true;
            this.angleLabel.Location = new System.Drawing.Point(20, 126);
            this.angleLabel.Name = "angleLabel";
            this.angleLabel.Size = new System.Drawing.Size(149, 13);
            this.angleLabel.TabIndex = 6;
            this.angleLabel.Text = "Угол наклона подставки (α)";
            //
            // depthLabel
            //
            this.depthLabel.AutoSize = true;
            this.depthLabel.Location = new System.Drawing.Point(20, 158);
            this.depthLabel.Name = "depthLabel";
            this.depthLabel.Size = new System.Drawing.Size(108, 13);
            this.depthLabel.TabIndex = 8;
            this.depthLabel.Text = "Глубина канавки (d)";
            //
            // lengthTextBox
            //
            this.lengthTextBox.Location = new System.Drawing.Point(180, 27);
            this.lengthTextBox.Name = "lengthTextBox";
            this.lengthTextBox.Size = new System.Drawing.Size(100, 20);
            this.lengthTextBox.TabIndex = 1;
            this.lengthTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            //
            // widthTextBox
            //
            this.widthTextBox.Location = new System.Drawing.Point(180, 59);
            this.widthTextBox.Name = "widthTextBox";
            this.widthTextBox.Size = new System.Drawing.Size(100, 20);
            this.widthTextBox.TabIndex = 3;
            this.widthTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            //
            // heightTextBox
            //
            this.heightTextBox.Location = new System.Drawing.Point(180, 91);
            this.heightTextBox.Name = "heightTextBox";
            this.heightTextBox.Size = new System.Drawing.Size(100, 20);
            this.heightTextBox.TabIndex = 5;
            this.heightTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            //
            // angleTextBox
            //
            this.angleTextBox.Location = new System.Drawing.Point(180, 123);
            this.angleTextBox.Name = "angleTextBox";
            this.angleTextBox.Size = new System.Drawing.Size(100, 20);
            this.angleTextBox.TabIndex = 7;
            this.angleTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            //
            // depthTextBox
            //
            this.depthTextBox.Location = new System.Drawing.Point(180, 155);
            this.depthTextBox.Name = "depthTextBox";
            this.depthTextBox.Size = new System.Drawing.Size(100, 20);
            this.depthTextBox.TabIndex = 9;
            this.depthTextBox.TextChanged += new System.EventHandler(this.ParameterTextBox_TextChanged);
            //
            // lengthRangeLabel
            //
            this.lengthRangeLabel.AutoSize = true;
            this.lengthRangeLabel.Location = new System.Drawing.Point(288, 30);
            this.lengthRangeLabel.Name = "lengthRangeLabel";
            this.lengthRangeLabel.Size = new System.Drawing.Size(70, 13);
            this.lengthRangeLabel.TabIndex = 10;
            this.lengthRangeLabel.Text = "мм (80–200)";
            //
            // widthRangeLabel
            //
            this.widthRangeLabel.AutoSize = true;
            this.widthRangeLabel.Location = new System.Drawing.Point(288, 62);
            this.widthRangeLabel.Name = "widthRangeLabel";
            this.widthRangeLabel.Size = new System.Drawing.Size(70, 13);
            this.widthRangeLabel.TabIndex = 11;
            this.widthRangeLabel.Text = "мм (60–120)";
            //
            // heightRangeLabel
            //
            this.heightRangeLabel.AutoSize = true;
            this.heightRangeLabel.Location = new System.Drawing.Point(288, 94);
            this.heightRangeLabel.Name = "heightRangeLabel";
            this.heightRangeLabel.Size = new System.Drawing.Size(64, 13);
            this.heightRangeLabel.TabIndex = 12;
            this.heightRangeLabel.Text = "мм (10–30)";
            //
            // angleRangeLabel
            //
            this.angleRangeLabel.AutoSize = true;
            this.angleRangeLabel.Location = new System.Drawing.Point(288, 126);
            this.angleRangeLabel.Name = "angleRangeLabel";
            this.angleRangeLabel.Size = new System.Drawing.Size(52, 13);
            this.angleRangeLabel.TabIndex = 13;
            this.angleRangeLabel.Text = "° (30–75)";
            //
            // depthRangeLabel
            //
            this.depthRangeLabel.AutoSize = true;
            this.depthRangeLabel.Location = new System.Drawing.Point(288, 158);
            this.depthRangeLabel.Name = "depthRangeLabel";
            this.depthRangeLabel.Size = new System.Drawing.Size(58, 13);
            this.depthRangeLabel.TabIndex = 14;
            this.depthRangeLabel.Text = "мм (5–15)";
            //
            // buildButton
            //
            this.buildButton.Location = new System.Drawing.Point(116, 195);
            this.buildButton.Name = "buildButton";
            this.buildButton.Size = new System.Drawing.Size(157, 33);
            this.buildButton.TabIndex = 15;
            this.buildButton.Text = "Построить";
            this.buildButton.UseVisualStyleBackColor = true;
            this.buildButton.Click += new System.EventHandler(this.BuildButton_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 249);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(390, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 16;
            //
            // statusLabel
            //
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(375, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 271);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.buildButton);
            this.Controls.Add(this.depthRangeLabel);
            this.Controls.Add(this.angleRangeLabel);
            this.Controls.Add(this.heightRangeLabel);
            this.Controls.Add(this.widthRangeLabel);
            this.Controls.Add(this.lengthRangeLabel);
            this.Controls.Add(this.depthTextBox);
            this.Controls.Add(this.angleTextBox);
            this.Controls.Add(this.heightTextBox);
            this.Controls.Add(this.widthTextBox);
            this.Controls.Add(this.lengthTextBox);
            this.Controls.Add(this.depthLabel);
            this.Controls.Add(this.angleLabel);
            this.Controls.Add(this.heightLabel);
            this.Controls.Add(this.widthLabel);
            this.Controls.Add(this.lengthLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Держатель телефона";
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        /// <summary>
        /// Подпись поля длины основания.
        /// </summary>
        private System.Windows.Forms.Label lengthLabel;
        /// <summary>
        /// Подпись поля ширины основания.
        /// </summary>
        private System.Windows.Forms.Label widthLabel;
        /// <summary>
        /// Подпись поля высоты основания.
        /// </summary>
        private System.Windows.Forms.Label heightLabel;
        /// <summary>
        /// Подпись поля угла наклона канавки.
        /// </summary>
        private System.Windows.Forms.Label angleLabel;
        /// <summary>
        /// Подпись поля глубины канавки.
        /// </summary>
        private System.Windows.Forms.Label depthLabel;
        /// <summary>
        /// Поле ввода длины основания.
        /// </summary>
        private System.Windows.Forms.TextBox lengthTextBox;
        /// <summary>
        /// Поле ввода ширины основания.
        /// </summary>
        private System.Windows.Forms.TextBox widthTextBox;
        /// <summary>
        /// Поле ввода высоты основания.
        /// </summary>
        private System.Windows.Forms.TextBox heightTextBox;
        /// <summary>
        /// Поле ввода угла наклона канавки.
        /// </summary>
        private System.Windows.Forms.TextBox angleTextBox;
        /// <summary>
        /// Поле ввода глубины канавки.
        /// </summary>
        private System.Windows.Forms.TextBox depthTextBox;
        /// <summary>
        /// Обозначение допустимого диапазона длины основания.
        /// </summary>
        private System.Windows.Forms.Label lengthRangeLabel;
        /// <summary>
        /// Обозначение допустимого диапазона ширины основания.
        /// </summary>
        private System.Windows.Forms.Label widthRangeLabel;
        /// <summary>
        /// Обозначение допустимого диапазона высоты основания.
        /// </summary>
        private System.Windows.Forms.Label heightRangeLabel;
        /// <summary>
        /// Обозначение допустимого диапазона угла наклона канавки.
        /// </summary>
        private System.Windows.Forms.Label angleRangeLabel;
        /// <summary>
        /// Обозначение допустимого диапазона глубины канавки.
        /// </summary>
        private System.Windows.Forms.Label depthRangeLabel;
        /// <summary>
        /// Кнопка построения держателя в КОМПАС-3D.
        /// </summary>
        private System.Windows.Forms.Button buildButton;
        /// <summary>
        /// Строка состояния формы.
        /// </summary>
        private System.Windows.Forms.StatusStrip statusStrip;
        /// <summary>
        /// Сообщение о результате построения или об ошибках ввода.
        /// </summary>
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        /// <summary>
        /// Всплывающие подсказки с описаниями ошибок ввода.
        /// </summary>
        private System.Windows.Forms.ToolTip toolTip;
    }
}

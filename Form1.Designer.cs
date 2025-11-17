namespace SteganographyKJB
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnEmbedWatermark = new System.Windows.Forms.Button();
            this.btnExtractWatermark = new System.Windows.Forms.Button();
            this.btnSaveImage = new System.Windows.Forms.Button();
            this.txtWatermark = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.btnLenght = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.Location = new System.Drawing.Point(12, 76);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(579, 357);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            // 
            // txtKey
            // 
            this.txtKey.Location = new System.Drawing.Point(12, 455);
            this.txtKey.Name = "txtKey";
            this.txtKey.Size = new System.Drawing.Size(369, 22);
            this.txtKey.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Фото";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 436);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ключ";
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(12, 12);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(119, 42);
            this.btnLoadImage.TabIndex = 4;
            this.btnLoadImage.Text = "Загрузить изображение";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnEmbedWatermark
            // 
            this.btnEmbedWatermark.Location = new System.Drawing.Point(137, 12);
            this.btnEmbedWatermark.Name = "btnEmbedWatermark";
            this.btnEmbedWatermark.Size = new System.Drawing.Size(119, 42);
            this.btnEmbedWatermark.TabIndex = 5;
            this.btnEmbedWatermark.Text = "Встроить сообщение";
            this.btnEmbedWatermark.UseVisualStyleBackColor = true;
            this.btnEmbedWatermark.Click += new System.EventHandler(this.btnEmbedWatermark_Click);
            // 
            // btnExtractWatermark
            // 
            this.btnExtractWatermark.Location = new System.Drawing.Point(262, 12);
            this.btnExtractWatermark.Name = "btnExtractWatermark";
            this.btnExtractWatermark.Size = new System.Drawing.Size(119, 42);
            this.btnExtractWatermark.TabIndex = 6;
            this.btnExtractWatermark.Text = "Извлечь сообщение";
            this.btnExtractWatermark.UseVisualStyleBackColor = true;
            this.btnExtractWatermark.Click += new System.EventHandler(this.btnExtractWatermark_Click);
            // 
            // btnSaveImage
            // 
            this.btnSaveImage.Location = new System.Drawing.Point(387, 12);
            this.btnSaveImage.Name = "btnSaveImage";
            this.btnSaveImage.Size = new System.Drawing.Size(119, 42);
            this.btnSaveImage.TabIndex = 7;
            this.btnSaveImage.Text = "Сохранить изображение";
            this.btnSaveImage.UseVisualStyleBackColor = true;
            this.btnSaveImage.Click += new System.EventHandler(this.btnSaveImage_Click);
            // 
            // txtWatermark
            // 
            this.txtWatermark.Location = new System.Drawing.Point(12, 499);
            this.txtWatermark.Name = "txtWatermark";
            this.txtWatermark.Size = new System.Drawing.Size(579, 22);
            this.txtWatermark.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 480);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Сообщение";
            // 
            // txtLength
            // 
            this.txtLength.Location = new System.Drawing.Point(387, 455);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(100, 22);
            this.txtLength.TabIndex = 10;
            // 
            // btnLenght
            // 
            this.btnLenght.Location = new System.Drawing.Point(493, 455);
            this.btnLenght.Name = "btnLenght";
            this.btnLenght.Size = new System.Drawing.Size(100, 25);
            this.btnLenght.TabIndex = 11;
            this.btnLenght.Text = "Рассчитать";
            this.btnLenght.UseVisualStyleBackColor = true;
            this.btnLenght.Click += new System.EventHandler(this.btnLenght_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(384, 436);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "Длина сообщения";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(603, 528);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnLenght);
            this.Controls.Add(this.txtLength);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtWatermark);
            this.Controls.Add(this.btnSaveImage);
            this.Controls.Add(this.btnExtractWatermark);
            this.Controls.Add(this.btnEmbedWatermark);
            this.Controls.Add(this.btnLoadImage);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.pictureBox);
            this.Name = "Form1";
            this.Text = "Алгоритм Куттера-Джордана-Боссена";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnEmbedWatermark;
        private System.Windows.Forms.Button btnExtractWatermark;
        private System.Windows.Forms.Button btnSaveImage;
        private System.Windows.Forms.TextBox txtWatermark;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtLength;
        private System.Windows.Forms.Button btnLenght;
        private System.Windows.Forms.Label label4;
    }
}


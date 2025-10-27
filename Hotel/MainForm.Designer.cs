namespace Hotel
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btn_normal = new Button();
            btn_premium = new Button();
            lbl_title = new Label();
            button1 = new Button();
            button3 = new Button();
            button4 = new Button();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_normal
            // 
            btn_normal.Image = (Image)resources.GetObject("btn_normal.Image");
            btn_normal.ImageAlign = ContentAlignment.BottomCenter;
            btn_normal.Location = new Point(332, 367);
            btn_normal.Name = "btn_normal";
            btn_normal.Size = new Size(435, 238);
            btn_normal.TabIndex = 0;
            btn_normal.Text = "Quarto Normal";
            btn_normal.TextAlign = ContentAlignment.BottomCenter;
            btn_normal.UseVisualStyleBackColor = true;
            btn_normal.Click += button1_Click;
            // 
            // btn_premium
            // 
            btn_premium.Image = (Image)resources.GetObject("btn_premium.Image");
            btn_premium.Location = new Point(332, 107);
            btn_premium.Name = "btn_premium";
            btn_premium.Size = new Size(435, 238);
            btn_premium.TabIndex = 1;
            btn_premium.Text = "Quarto Premium";
            btn_premium.TextAlign = ContentAlignment.BottomCenter;
            btn_premium.UseVisualStyleBackColor = true;
            btn_premium.Click += btn_premium_Click;
            // 
            // lbl_title
            // 
            lbl_title.AutoSize = true;
            lbl_title.BackColor = Color.Transparent;
            lbl_title.Font = new Font("Segoe UI", 21F);
            lbl_title.ForeColor = SystemColors.WindowFrame;
            lbl_title.Location = new Point(306, 55);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(490, 38);
            lbl_title.TabIndex = 2;
            lbl_title.Text = "Escolha um tipo de quato para reserva";
            // 
            // button1
            // 
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(107, 634);
            button1.Name = "button1";
            button1.Size = new Size(75, 47);
            button1.TabIndex = 4;
            button1.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(604, 634);
            button3.Name = "button3";
            button3.Size = new Size(75, 47);
            button3.TabIndex = 6;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.Location = new Point(838, 634);
            button4.Name = "button4";
            button4.Size = new Size(75, 47);
            button4.TabIndex = 7;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button2
            // 
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(332, 634);
            button2.Name = "button2";
            button2.Size = new Size(79, 47);
            button2.TabIndex = 5;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(-8, 634);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1051, 66);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(997, 677);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(pictureBox1);
            Controls.Add(lbl_title);
            Controls.Add(btn_premium);
            Controls.Add(btn_normal);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_normal;
        private Button btn_premium;
        private Label lbl_title;
        private Button button1;
        private Button button3;
        private Button button4;
        private Button button2;
        private PictureBox pictureBox1;
    }
}
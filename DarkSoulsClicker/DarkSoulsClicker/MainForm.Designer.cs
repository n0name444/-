namespace DarkSoulsClicker
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            clickerButton = new Button();
            panelHpBox = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pageSetupDialog1 = new PageSetupDialog();
            hpPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)panelHpBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // clickerButton
            // 
            clickerButton.Location = new Point(28, 69);
            clickerButton.Name = "clickerButton";
            clickerButton.Size = new Size(359, 480);
            clickerButton.TabIndex = 0;
            clickerButton.Text = "Противник";
            clickerButton.UseVisualStyleBackColor = true;
            clickerButton.Click += clickerButton_Click;
            // 
            // panelHpBox
            // 
            panelHpBox.BackColor = Color.Transparent;
            panelHpBox.Image = Properties.Resources.image_Photoroom__6_;
            panelHpBox.Location = new Point(382, 51);
            panelHpBox.Name = "panelHpBox";
            panelHpBox.Size = new Size(740, 46);
            panelHpBox.SizeMode = PictureBoxSizeMode.StretchImage;
            panelHpBox.TabIndex = 3;
            panelHpBox.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(426, 166);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(33, 32);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(426, 204);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(33, 26);
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // hpPanel
            // 
            hpPanel.Location = new Point(439, 69);
            hpPanel.Name = "hpPanel";
            hpPanel.Size = new Size(648, 28);
            hpPanel.TabIndex = 6;
            hpPanel.Paint += hpPanel_Paint;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._3xg517xjh2o71;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1114, 602);
            Controls.Add(hpPanel);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(panelHpBox);
            Controls.Add(clickerButton);
            DoubleBuffered = true;
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)panelHpBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button clickerButton;
        private PictureBox panelHpBox;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PageSetupDialog pageSetupDialog1;
        private Panel hpPanel;
    }
}

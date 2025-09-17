namespace ColoringAppFixed
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button loadButton;
        private System.Windows.Forms.FlowLayoutPanel colorPalette;
        private System.Windows.Forms.Button btnColorRed;
        private System.Windows.Forms.Button btnColorBlue;
        private System.Windows.Forms.Button btnColorGreen;
        private System.Windows.Forms.Button btnColorYellow;
        private System.Windows.Forms.Button btnColorBlack;
        private System.Windows.Forms.Button btnCustomColor;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button printButton;
        private System.Windows.Forms.Label lblMessage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.loadButton = new System.Windows.Forms.Button();
            this.colorPalette = new System.Windows.Forms.FlowLayoutPanel();
            this.btnColorRed = new System.Windows.Forms.Button();
            this.btnColorBlue = new System.Windows.Forms.Button();
            this.btnColorGreen = new System.Windows.Forms.Button();
            this.btnColorYellow = new System.Windows.Forms.Button();
            this.btnColorBlack = new System.Windows.Forms.Button();
            this.btnCustomColor = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.clearButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.printButton = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // loadButton
            // 
            this.loadButton.Location = new System.Drawing.Point(12, 12);
            this.loadButton.Name = "loadButton";
            this.loadButton.Size = new System.Drawing.Size(420, 36);
            this.loadButton.TabIndex = 0;
            this.loadButton.Text = "Загрузить изображение / шаблон";
            this.loadButton.UseVisualStyleBackColor = true;
            this.loadButton.Click += new System.EventHandler(this.loadButton_Click);
            // 
            // colorPalette
            // 
            this.colorPalette.Location = new System.Drawing.Point(12, 54);
            this.colorPalette.Name = "colorPalette";
            this.colorPalette.Size = new System.Drawing.Size(420, 48);
            // add buttons
            this.btnColorRed = new System.Windows.Forms.Button();
            this.btnColorBlue = new System.Windows.Forms.Button();
            this.btnColorGreen = new System.Windows.Forms.Button();
            this.btnColorYellow = new System.Windows.Forms.Button();
            this.btnColorBlack = new System.Windows.Forms.Button();
            this.btnCustomColor = new System.Windows.Forms.Button();

            this.btnColorRed.Size = new System.Drawing.Size(40,40);
            this.btnColorRed.BackColor = System.Drawing.Color.Red;
            this.btnColorRed.Click += new System.EventHandler(this.colorButton_Click);

            this.btnColorBlue.Size = new System.Drawing.Size(40,40);
            this.btnColorBlue.BackColor = System.Drawing.Color.Blue;
            this.btnColorBlue.Click += new System.EventHandler(this.colorButton_Click);

            this.btnColorGreen.Size = new System.Drawing.Size(40,40);
            this.btnColorGreen.BackColor = System.Drawing.Color.Green;
            this.btnColorGreen.Click += new System.EventHandler(this.colorButton_Click);

            this.btnColorYellow.Size = new System.Drawing.Size(40,40);
            this.btnColorYellow.BackColor = System.Drawing.Color.Yellow;
            this.btnColorYellow.Click += new System.EventHandler(this.colorButton_Click);

            this.btnColorBlack.Size = new System.Drawing.Size(40,40);
            this.btnColorBlack.BackColor = System.Drawing.Color.Black;
            this.btnColorBlack.Click += new System.EventHandler(this.colorButton_Click);

            this.btnCustomColor.Size = new System.Drawing.Size(80,40);
            this.btnCustomColor.Text = "...";
            this.btnCustomColor.Click += new System.EventHandler(this.customColorButton_Click);

            this.colorPalette.Controls.Add(this.btnColorRed);
            this.colorPalette.Controls.Add(this.btnColorBlue);
            this.colorPalette.Controls.Add(this.btnColorGreen);
            this.colorPalette.Controls.Add(this.btnColorYellow);
            this.colorPalette.Controls.Add(this.btnColorBlack);
            this.colorPalette.Controls.Add(this.btnCustomColor);

            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 110);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(640, 480);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseClick);
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(12, 600);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(100, 36);
            this.clearButton.Text = "Очистить";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(130, 600);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(100, 36);
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // printButton
            // 
            this.printButton.Location = new System.Drawing.Point(250, 600);
            this.printButton.Name = "printButton";
            this.printButton.Size = new System.Drawing.Size(100, 36);
            this.printButton.Text = "Печать";
            this.printButton.UseVisualStyleBackColor = true;
            this.printButton.Click += new System.EventHandler(this.printButton_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.Location = new System.Drawing.Point(370, 600);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(282, 36);
            this.lblMessage.Text = "Готово";
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(664, 650);
            this.Controls.Add(this.loadButton);
            this.Controls.Add(this.colorPalette);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.printButton);
            this.Controls.Add(this.lblMessage);
            this.Text = "Электронная раскраска — Fixed";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace formMain_ID
{
    partial class FormAbout
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox pictureBoxAuthor_ID;
        private Label labelInfo_ID;
        private Button buttonClose_ID;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "О программе";

            pictureBoxAuthor_ID = new PictureBox();
            labelInfo_ID = new Label();
            buttonClose_ID = new Button();

            // pictureBoxAuthor_ID
            pictureBoxAuthor_ID.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxAuthor_ID.Image = Image.FromFile(@"C:\flyagIvan\Tyuiu.FlyagID.Sprint7\files\img\author_image.jpg"); 
            pictureBoxAuthor_ID.Location = new Point(20, 20);
            pictureBoxAuthor_ID.Name = "pictureBoxAuthor_ID";
            pictureBoxAuthor_ID.Size = new Size(180, 220);
            pictureBoxAuthor_ID.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAuthor_ID.TabIndex = 0;
            pictureBoxAuthor_ID.TabStop = false;

            // labelInfo_ID
            labelInfo_ID.Font = new Font("Segoe UI", 10F);
            labelInfo_ID.Location = new Point(220, 20);
            labelInfo_ID.Name = "labelInfo_ID";
            labelInfo_ID.Size = new Size(430, 265);
            labelInfo_ID.TabIndex = 1;
            labelInfo_ID.Text = "Разработчик: Иван Фляг Дмитриевич\nГруппа: ИСПб-25-1\n\nОписание программы...\n";

            // buttonClose_ID
            buttonClose_ID.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonClose_ID.Location = new Point(56, 260);
            buttonClose_ID.Name = "buttonClose_ID";
            buttonClose_ID.Size = new Size(100, 30);
            buttonClose_ID.TabIndex = 2;
            buttonClose_ID.Text = "Закрыть";
            buttonClose_ID.Click += buttonClose_ID_Click;

            // FormAbout
            this.ClientSize = new Size(680, 302);
            this.Controls.Add(pictureBoxAuthor_ID);
            this.Controls.Add(labelInfo_ID);
            this.Controls.Add(buttonClose_ID);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAbout";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "О программе";
        }
    }
}

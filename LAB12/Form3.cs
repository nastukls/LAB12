using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public partial class Form3 : Form
    {
        
        public Form3(Contact contact)
        {
            InitializeComponent();

            this.Controls.Clear();
            this.Text = "Информация о контакте";
            this.ClientSize = new Size(600, 230);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label labelTitle = new Label();
            labelTitle.Name = "labelTitle";
            labelTitle.Text = "ИНФОРМАЦИЯ О КОНТАКТЕ";
            labelTitle.Location = new Point(20, 15);
            labelTitle.Size = new Size(560, 45);
            labelTitle.AutoSize = false;
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            labelTitle.ForeColor = Color.Black;
            this.Controls.Add(labelTitle);

            labelTitle.Left = (this.ClientSize.Width - labelTitle.Width) / 2;

            Label labelName = new Label();
            labelName.Name = "labelName";
            labelName.Text = "Имя: " + contact.Name;
            labelName.Location = new Point(30, 80);
            labelName.AutoSize = true;
            labelName.Font = new Font("Arial", 12);
            this.Controls.Add(labelName);

            Label labelCity = new Label();
            labelCity.Name = "labelCity";
            labelCity.Text = "Город: " + contact.City;
            labelCity.Location = new Point(30, 120);
            labelCity.AutoSize = true;
            labelCity.Font = new Font("Arial", 12);
            this.Controls.Add(labelCity);

            Label labelPhone = new Label();
            labelPhone.Name = "labelPhone";
            labelPhone.Text = "Телефон: " + contact.Phone;
            labelPhone.Location = new Point(30, 160);
            labelPhone.AutoSize = true;
            labelPhone.Font = new Font("Arial", 12);
            this.Controls.Add(labelPhone);
        }
    }
}


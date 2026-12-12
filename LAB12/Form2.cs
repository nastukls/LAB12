using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public partial class Form2 : Form
    {
        TextBox textBoxName;
        TextBox textBoxCity;
        TextBox textBoxPhone;

        public Contact NewContact { get; private set; }

        public Form2()
        {
            InitializeComponent();

            this.Text = "Добавление контакта";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;

            Label labelName = new Label();
            labelName.Text = "Имя:";
            labelName.Location = new Point(20, 25);
            labelName.AutoSize = true;
            this.Controls.Add(labelName);

            textBoxName = new TextBox();
            textBoxName.Location = new Point(130, 20);
            textBoxName.Width = 210;
            this.Controls.Add(textBoxName);

            Label labelCity = new Label();
            labelCity.Text = "Город:";
            labelCity.Location = new Point(20, 70);
            labelCity.AutoSize = true;
            this.Controls.Add(labelCity);

            textBoxCity = new TextBox();
            textBoxCity.Location = new Point(130, 65);
            textBoxCity.Width = 210;
            this.Controls.Add(textBoxCity);

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон:";
            labelPhone.Location = new Point(20, 115);
            labelPhone.AutoSize = true;
            this.Controls.Add(labelPhone);

            textBoxPhone = new TextBox();
            textBoxPhone.Location = new Point(130, 110);
            textBoxPhone.Width = 210;
            this.Controls.Add(textBoxPhone);

            Button buttonAdd = new Button();
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(50, 180);
            buttonAdd.Size = new Size(120, 35);
            buttonAdd.Click += buttonAdd_Click;
            this.Controls.Add(buttonAdd);

            Button buttonCancel = new Button();
            buttonCancel.Text = "Отмена";
            buttonCancel.Location = new Point(200, 180);
            buttonCancel.Size = new Size(120, 35);
            buttonCancel.Click += buttonCancel_Click;
            this.Controls.Add(buttonCancel);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text == "")
            {
                MessageBox.Show(
                    "Введите имя контакта.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            NewContact = new Contact();

            NewContact.Name = textBoxName.Text;
            NewContact.City = textBoxCity.Text;
            NewContact.Phone = textBoxPhone.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
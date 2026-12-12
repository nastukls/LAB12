using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

namespace LAB12
{
    public partial class Form1 : Form
    {
        BindingList<Contact> contacts = new BindingList<Contact>();
        BindingSource bindingSource = new BindingSource();

        DataGridView dataGridViewContacts;
        Label labelStatus;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Мои контакты";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label labelTitle = new Label();
            labelTitle.Text = "МОИ КОНТАКТЫ";
            labelTitle.Location = new Point(20, 5);
            labelTitle.Size = new Size(740, 55);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Font = new Font("Arial", 22, FontStyle.Bold);
            labelTitle.ForeColor = Color.Black;
            this.Controls.Add(labelTitle);

            dataGridViewContacts = new DataGridView();
            dataGridViewContacts.Name = "dataGridViewContacts";
            dataGridViewContacts.Location = new Point(20, 85);
            dataGridViewContacts.Size = new Size(740, 255);
            dataGridViewContacts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewContacts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridViewContacts.MultiSelect = false;
            dataGridViewContacts.ReadOnly = true;
            dataGridViewContacts.AllowUserToAddRows = false;

            this.Controls.Add(dataGridViewContacts);

            contacts.Add(new Contact
            {
                Name = "Анна",
                City = "Барановичи",
                Phone = "+375 29 238-85-39"
            });

            contacts.Add(new Contact
            {
                Name = "Илья",
                City = "Гродно",
                Phone = "+375 29 896-69-31"
            });

            contacts.Add(new Contact
            {
                Name = "Марта",
                City = "Брест",
                Phone = "+375 33 900-02-14"
            });

            bindingSource.DataSource = contacts;
            dataGridViewContacts.DataSource = bindingSource;

            dataGridViewContacts.Columns["Name"].HeaderText = "Имя";
            dataGridViewContacts.Columns["City"].HeaderText = "Город";
            dataGridViewContacts.Columns["Phone"].HeaderText = "Телефон";

            Button buttonAdd = new Button();
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(20, 360);
            buttonAdd.AutoSize = true;
            buttonAdd.Click += buttonAdd_Click;
            this.Controls.Add(buttonAdd);

            Button buttonDetails = new Button();
            buttonDetails.Name = "buttonDetails";
            buttonDetails.Text = "Подробности";
            buttonDetails.Location = new Point(190, 360);
            buttonDetails.AutoSize = true;
            buttonDetails.Click += buttonDetails_Click;
            this.Controls.Add(buttonDetails);

            Button buttonDelete = new Button();
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Text = "Удалить";
            buttonDelete.Location = new Point(390, 360);
            buttonDelete.AutoSize = true;
            buttonDelete.Click += buttonDelete_Click;
            this.Controls.Add(buttonDelete);

            labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Location = new Point(20, 420);
            labelStatus.Size = new Size(740, 25);
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(labelStatus);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Form2 addForm = new Form2();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                contacts.Add(addForm.NewContact);

                labelStatus.Text = "Контакт добавлен";

                MessageBox.Show(
                    "Контакт успешно добавлен!",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void buttonDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewContacts.CurrentRow == null)
            {
                MessageBox.Show(
                    "Сначала выберите контакт.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Contact contact =
                dataGridViewContacts.CurrentRow.DataBoundItem as Contact;

            if (contact != null)
            {
                Form3 detailsForm = new Form3(contact);
                detailsForm.Show();

                labelStatus.Text = "Открыты подробности контакта";
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewContacts.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите контакт для удаления.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Contact contact =
                dataGridViewContacts.CurrentRow.DataBoundItem as Contact;

            if (contact != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить контакт?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    contacts.Remove(contact);

                    labelStatus.Text = "Контакт удалён";

                    MessageBox.Show(
                        "Контакт успешно удалён!",
                        "Информация",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }
    }
}
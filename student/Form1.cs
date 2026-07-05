using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace student
{
    public partial class Form1 : Form
    {
        string connectionString = "Server=127.0.0.1;Port=3306;Database=studentdb1;Uid=root;Pwd=;";
        private int studentId = 0;
        private Image bgImage;

        public Form1()
        {
            InitializeComponent();

            DesignForm();
            CenterControls();

            // DataGridView Settings
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            LoadStudents();
        }

        private void DesignForm()
        {
            // Form
            bgImage = Image.FromFile(@"Images\salu.png");
            this.Text = "Student Management System";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.WhiteSmoke;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 12);

            // Labels
            label1.Text = "First Name";
            label2.Text = "Last Name";
            label3.Text = "City";
            label4.Text = "Pincode";

            Label[] labels = { label1, label2, label3, label4 };

            foreach (Label lbl in labels)
            {
                lbl.Font = new Font("Segoe UI", 18, FontStyle.Bold);

                lbl.ForeColor = Color.Gold;     // Yellow
                                                // ya
                                                // lbl.ForeColor = Color.DarkBlue;

                lbl.BackColor = Color.Transparent;
                lbl.AutoSize = true;
            }

            // TextBoxes
            TextBox[] txts = { textBox1, textBox2, textBox3, textBox4 };

            foreach (TextBox txt in txts)
            {
                txt.Font = new Font("Segoe UI", 14, FontStyle.Bold);

                txt.Size = new Size(320, 40);

                txt.BackColor = Color.White;

                txt.ForeColor = Color.DarkBlue;

                txt.BorderStyle = BorderStyle.FixedSingle;
            }

            // Button
            button1.Text = "💾 SAVE";
            button1.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            button1.BackColor = Color.DarkRed;
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Size = new Size(220, 60);
            button1.Cursor = Cursors.Hand;

            // Buttons
            Button[] buttons = { button1, Update, Delete, Clear };

            foreach (Button btn in buttons)
            {
                btn.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                btn.Size = new Size(180, 60);   // Same Size
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.ForeColor = Color.White;
                btn.Cursor = Cursors.Hand;
            }

            // Individual Colors
            button1.BackColor = Color.DarkRed;       // Save
            Update.BackColor = Color.DodgerBlue;     // Update
            Delete.BackColor = Color.Crimson;        // Delete
            Clear.BackColor = Color.Gray;            // Clear

            button1.Text = "💾 SAVE";
            Update.Text = "✏ UPDATE";
            Delete.Text = "🗑 DELETE";
            Clear.Text = "🧹 CLEAR";
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkRed;

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            dataGridView1.ColumnHeadersHeight = 40;

            dataGridView1.RowTemplate.Height = 35;
        }

        private void CenterControls()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            int startX = (formWidth - 600) / 2;
            int startY = (formHeight - 350) / 2;

            label1.Location = new Point(startX, startY);
            textBox1.Location = new Point(startX + 250, startY);

            label2.Location = new Point(startX, startY + 70);
            textBox2.Location = new Point(startX + 250, startY + 70);

            label3.Location = new Point(startX, startY + 140);
            textBox3.Location = new Point(startX + 250, startY + 140);

            label4.Location = new Point(startX, startY + 210);
            textBox4.Location = new Point(startX + 250, startY + 210);

            button1.Location = new Point(startX, startY + 320);

            Update.Location = new Point(startX + 220, startY + 320);

            Delete.Location = new Point(startX + 440, startY + 320);

            Clear.Location = new Point(startX + 660, startY + 320);
            dataGridView1.Location = new Point(20, startY + 420);

            dataGridView1.Size = new Size(
                this.ClientSize.Width - 40,
                this.ClientSize.Height - (startY + 450));

        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterControls();

        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (bgImage != null)
            {
                e.Graphics.DrawImage(
                    bgImage,
                    new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string query = @"INSERT INTO students
                                    (firstname, lastname, city, pincode)
                                    VALUES
                                    (@fname,@lname,@city,@pin)";

                    MySqlCommand cmd = new MySqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@fname", textBox1.Text);
                    cmd.Parameters.AddWithValue("@lname", textBox2.Text);
                    cmd.Parameters.AddWithValue("@city", textBox3.Text);
                    cmd.Parameters.AddWithValue("@pin", textBox4.Text);

                    cmd.ExecuteNonQuery();
                    LoadStudents();

                    MessageBox.Show(
                        "Student Record Saved Successfully!",
                        "SUCCESS",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();

                    textBox1.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "DATABASE ERROR",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        private void LoadStudents()
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM students";

                MySqlDataAdapter da = new MySqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;

                // DataGridView Settings
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                studentId = Convert.ToInt32(row.Cells["id"].Value);

                textBox1.Text = row.Cells["firstname"].Value.ToString();
                textBox2.Text = row.Cells["lastname"].Value.ToString();
                textBox3.Text = row.Cells["city"].Value.ToString();
                textBox4.Text = row.Cells["pincode"].Value.ToString();

            }
        }


        private void Update_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE students
                         SET firstname=@fname,
                             lastname=@lname,
                             city=@city,
                             pincode=@pin
                         WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@fname", textBox1.Text);
                cmd.Parameters.AddWithValue("@lname", textBox2.Text);
                cmd.Parameters.AddWithValue("@city", textBox3.Text);
                cmd.Parameters.AddWithValue("@pin", textBox4.Text);
                cmd.Parameters.AddWithValue("@id", studentId);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Record Updated Successfully");

                LoadStudents();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM students WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", studentId);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Record Deleted Successfully");

                LoadStudents();
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            studentId = 0;

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            textBox1.Focus();
        }

    }


}
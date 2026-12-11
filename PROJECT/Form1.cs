using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace PROJECT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(LoginForm.CurrentUser) && LoginForm.CurrentUser != "ADMIN")
            {
                txtAuthor.Text = LoginForm.CurrentUser;
            }
            this.FormClosed += (s, args) => Application.Exit();
            dtpDate.Enabled = false;
        }

        private string reviewsFile = "reviews.json";

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите имя или никнейм.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return;
            }
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите категорию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtReviewText.Text))
            {
                MessageBox.Show("Введите текст отзыва.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtReviewText.Focus();
                return;
            }
            Review review = new Review
            {
                Author = txtAuthor.Text.Trim(),
                Date = dtpDate.Value,
                Category = cmbCategory.SelectedItem.ToString(),
                Text = txtReviewText.Text.Trim(),
                Rating = (int)numRating.Value,
                Contact = txtContact.Text.Trim()
            };
            SaveReview(review);
            MessageBox.Show("Отзыв сохранён.");
            ClearForm();
        }
            private void SaveReview(Review review)
        {
            List<Review> reviews = LoadReviews();
            reviews.Add(review);

            string json = JsonSerializer.Serialize(reviews, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            File.WriteAllText(reviewsFile, json);
        }

        private List<Review> LoadReviews()
        {
            if (!File.Exists(reviewsFile))
                return new List<Review>();

            string json = File.ReadAllText(reviewsFile);
            return JsonSerializer.Deserialize<List<Review>>(json) ?? new List<Review>();
        }

        private void ClearForm()
        {
            txtAuthor.ReadOnly = true;
            txtReviewText.Clear();
            cmbCategory.SelectedIndex = -1;
            numRating.Value = 3;
            dtpDate.Value = DateTime.Now;
            dtpDate.Enabled = false;
            txtContact.Clear();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm.CurrentUser = "";
            LoginForm login = new LoginForm();
            login.Show();

            this.Hide();
        }
    }
}
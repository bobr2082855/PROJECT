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
using System.CodeDom;
using System.Collections.Specialized;

namespace PROJECT
{
    public partial class AdminForm : Form
    {
        private string reviewsFile = "reviews.json";
        private List<Review> allReviews = new List<Review>();
        public AdminForm()
        {
            InitializeComponent();

            cmbFilterCategory.SelectedIndex = 0;
            cmbFilterRating.SelectedIndex = 0;

            LoadData();
            this.FormClosed += (s, args) => Application.Exit();
        }


        private void LoadData()
        {
            if (!File.Exists(reviewsFile))
            {
                allReviews = new List<Review>();
            }
            else
            {
                string json = File.ReadAllText(reviewsFile);
                allReviews = JsonSerializer.Deserialize<List<Review>>(json) ?? new List<Review>();
            }
            ApplyFilters();
        }
        private void ApplyFilters()
        {
            var filtered = allReviews.AsEnumerable();
            if(cmbFilterCategory.SelectedIndex > 0)
            {
                string cat = cmbFilterCategory.SelectedItem.ToString();
                filtered = filtered.Where(r => r.Category == cat);
            }

            if (cmbFilterRating.SelectedIndex > 0)
            {
                int rating = int.Parse(cmbFilterRating.SelectedItem.ToString());
                filtered = filtered.Where(r => r.Rating == rating);
            }
            dgvReviews.DataSource = null;
            dgvReviews.DataSource = filtered.ToList();

            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            if (allReviews.Count == 0)
            {
                lblAverageAll.Text = "Средняя оценка: нет данных";
                lblAverageByCategory.Text = "";
                return;
            }

            double avgAll = allReviews.Average(r => r.Rating);
            lblAverageAll.Text = $"Общая средняя оценка: {avgAll:F2}";
            var byCategory = allReviews.GroupBy(r => r.Category)
                .Select(g => $"{g.Key}: {g.Average(r => r.Rating):F2}");

            lblAverageByCategory.Text = string.Join("   |   ", byCategory);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnShowCritical_Click(object sender, EventArgs e)
        {
            var critical = allReviews.Where(r => r.Rating <= 2).ToList();
            dgvReviews.DataSource = null;
            dgvReviews.DataSource = critical.ToList();

            if(critical.Count == 0)
            {
                MessageBox.Show("Критических отзывов нет.");
            }
        }

        private void cmbFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbFilterRating_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}

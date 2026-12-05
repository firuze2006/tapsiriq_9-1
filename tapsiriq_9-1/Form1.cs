
using System;
using System.Linq;
using System.Data.Entity;
using System.Windows.Forms;

namespace tapsiriq_9_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            numQiymet.Minimum = 0;
            numQiymet.Maximum = 100;

            dgvQiymetler.AutoGenerateColumns = true;

            btnElaveEt.Click += btnElaveEt_Click;
            btnYenile.Click += btnYenile_Click;
            btnSil.Click += btnSil_Click;

            cmbTelebe.SelectedIndexChanged += cmbTelebe_SelectedIndexChanged;
            dgvQiymetler.SelectionChanged += dgvQiymetler_SelectionChanged;

            ComboBoxlariDoldur();
            QiymetleriGoster();
        }

        private void ComboBoxlariDoldur()
        {
            using (var db = new SchoolContext())
            {
                cmbTelebe.DataSource = db.Students.ToList();
                cmbTelebe.DisplayMember = "FullName";
                cmbTelebe.ValueMember = "StudentId";

                cmbFenn.DataSource = db.Courses.ToList();
                cmbFenn.DisplayMember = "CourseName";
                cmbFenn.ValueMember = "CourseId";
            }
        }

        private void QiymetleriGoster()
        {
            using (var db = new SchoolContext())
            {
                var siyahi = db.Grades
                    .Include(g => g.Student)
                    .Include(g => g.Course)
                    .Select(g => new
                    {
                        g.GradeId,
                        Telebe = g.Student.FullName,
                        Fenn = g.Course.CourseName,
                        Qiymet = g.Score
                    })
                    .ToList();

                dgvQiymetler.DataSource = siyahi;

                dgvQiymetler.Columns["GradeId"].Visible = false;
                dgvQiymetler.Columns["Telebe"].HeaderText = "Tələbə";
                dgvQiymetler.Columns["Fenn"].HeaderText = "Fənn";
                dgvQiymetler.Columns["Qiymet"].HeaderText = "Qiymət";
            }

            OrtaQiymetiHesabla();
        }

        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            if (cmbTelebe.SelectedValue == null || cmbFenn.SelectedValue == null)
            {
                MessageBox.Show("Tələbə və fənn seçin!");
                return;
            }

            using (var db = new SchoolContext())
            {
                Grade yeni = new Grade
                {
                    StudentId = Convert.ToInt32(cmbTelebe.SelectedValue),
                    CourseId = Convert.ToInt32(cmbFenn.SelectedValue),
                    Score = (int)numQiymet.Value
                };

                db.Grades.Add(yeni);
                db.SaveChanges();
            }

            MessageBox.Show("Qiymət əlavə edildi!");
            QiymetleriGoster();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            if (dgvQiymetler.CurrentRow == null)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən qiymət seçin!");
                return;
            }

            int id = Convert.ToInt32(
                dgvQiymetler.CurrentRow.Cells["GradeId"].Value);

            using (var db = new SchoolContext())
            {
                var qiymet = db.Grades.Find(id);

                if (qiymet != null)
                {
                    qiymet.StudentId = Convert.ToInt32(cmbTelebe.SelectedValue);
                    qiymet.CourseId = Convert.ToInt32(cmbFenn.SelectedValue);
                    qiymet.Score = (int)numQiymet.Value;

                    db.SaveChanges();
                }
            }

            MessageBox.Show("Qiymət yeniləndi!");
            QiymetleriGoster();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvQiymetler.CurrentRow == null)
            {
                MessageBox.Show("Silmək üçün cədvəldən qiymət seçin!");
                return;
            }

            DialogResult cavab = MessageBox.Show(
                "Seçilmiş qiyməti silmək istəyirsiniz?",
                "Təsdiq",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cavab == DialogResult.Yes)
            {
                int id = Convert.ToInt32(
                    dgvQiymetler.CurrentRow.Cells["GradeId"].Value);

                using (var db = new SchoolContext())
                {
                    var qiymet = db.Grades.Find(id);

                    if (qiymet != null)
                    {
                        db.Grades.Remove(qiymet);
                        db.SaveChanges();
                    }
                }

                MessageBox.Show("Qiymət silindi!");
                QiymetleriGoster();
            }
        }

        private void dgvQiymetler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvQiymetler.CurrentRow == null ||
                dgvQiymetler.CurrentRow.Cells["GradeId"].Value == null)
                return;

            string telebe = dgvQiymetler.CurrentRow.Cells["Telebe"].Value.ToString();
            string fenn = dgvQiymetler.CurrentRow.Cells["Fenn"].Value.ToString();
            int qiymet = Convert.ToInt32(
                dgvQiymetler.CurrentRow.Cells["Qiymet"].Value);

            cmbTelebe.SelectedIndex = cmbTelebe.FindStringExact(telebe);
            cmbFenn.SelectedIndex = cmbFenn.FindStringExact(fenn);
            numQiymet.Value = qiymet;
        }

        private void cmbTelebe_SelectedIndexChanged(object sender, EventArgs e)
        {
            OrtaQiymetiHesabla();
        }

        private void OrtaQiymetiHesabla()
        {
            if (cmbTelebe.SelectedValue == null ||
                !(cmbTelebe.SelectedValue is int))
                return;

            int telebeId = Convert.ToInt32(cmbTelebe.SelectedValue);

            using (var db = new SchoolContext())
            {
                var qiymetler = db.Grades
                    .Where(g => g.StudentId == telebeId);

                if (qiymetler.Any())
                {
                    double orta = qiymetler.Average(g => g.Score);
                    lblOrta.Text = "Orta qiymət: " + orta.ToString("0.00");
                }
                else
                {
                    lblOrta.Text = "Orta qiymət: Qiymət yoxdur";
                }
            }
        }
    }
}

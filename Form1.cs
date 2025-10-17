using LAB5_BUS;
using LAB5_DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LAB5_GUI
{
    public partial class Form1 : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private string avatarFilePath = string.Empty;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                setGridViewStyle();
                var listFacultys = facultyService.GetAll();
                var listStudents = studentService.GetAll();
                FillFalcultyCombobox(listFacultys);
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

            private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            listFacultys.Insert(0, new Faculty());
            this.cmbFaculty.DataSource = listFacultys;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }
        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                if (item.Faculty != null)
                    dgvStudent.Rows[index].Cells[2].Value =
                    item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore + "";
                if (item.MajorID != null)
                    dgvStudent.Rows[index].Cells[4].Value = item.Major.Name + "";
                LoadAvatar(item.StudentID);
            }
        }
        public void setGridViewStyle()
        {
            dgvStudent.BorderStyle = BorderStyle.None;
            dgvStudent.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvStudent.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStudent.BackgroundColor = Color.White;
            dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

       


        private void LoadAvatar(string studentID)
        {
            // Define folder path and constants
            const string ImagesFolderName = "Images";
            string folderPath = Path.Combine(Application.StartupPath, ImagesFolderName);

            // Retrieve student information
            var student = studentService.FindById(studentID);

            if (student == null || string.IsNullOrEmpty(student.Avatar))
            {
                picAvatar.Image = null;
                return;
            }

            // Build the avatar file path
            string avatarFilePath = Path.Combine(folderPath, student.Avatar);

            // Check if the avatar file exists and load it
            if (File.Exists(avatarFilePath))
            {
                try
                {
                    using (var avatarImage = Image.FromFile(avatarFilePath))
                    {
                        picAvatar.Image = new Bitmap(avatarImage);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading avatar: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    picAvatar.Image = null;
                }
            }
            else
            {
                picAvatar.Image = null;
            }
        }


        private string SaveAvatar(string sourceFilePath, string studentID)
        {
            const string ImagesFolderName = "Images";

            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(sourceFilePath) || string.IsNullOrWhiteSpace(studentID))
                {
                    throw new ArgumentException("Source file path and student ID must not be null or empty.");
                }

                if (!File.Exists(sourceFilePath))
                {
                    throw new FileNotFoundException($"Source file not found: {sourceFilePath}");
                }

                // Create target folder if it doesn't exist
                string folderPath = Path.Combine(Application.StartupPath, ImagesFolderName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Construct target file path
                string fileExtension = Path.GetExtension(sourceFilePath);
                string targetFileName = $"{studentID}{fileExtension}";
                string targetFilePath = Path.Combine(folderPath, targetFileName);

                // Copy the file to the target path
                File.Copy(sourceFilePath, targetFilePath, overwrite: true);

                // Return the relative file name (e.g., "studentID.jpg")
                return targetFileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving avatar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private void btnload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    avatarFilePath = openFileDialog.FileName;
                    picAvatar.Image = Image.FromFile(avatarFilePath);
                }
            }
        }

        private void btnAdd_Update_Click(object sender, EventArgs e)
        {
            try
            {
                // Retrieve or create a new student
                var student = studentService.FindById(txtID.Text) ?? new Student();

                student.StudentID = txtID.Text.Trim();
                student.FullName = txtName.Text.Trim();
                student.AverageScore = double.Parse(txtAverageScore.Text);
                student.FacultyID = Convert.ToInt32(cmbFaculty.SelectedValue.ToString());

                // Check if an avatar file has been selected
                if (!string.IsNullOrEmpty(avatarFilePath))
                {
                    string avatarFileName = SaveAvatar(avatarFilePath, txtID.Text);

                    if (!string.IsNullOrEmpty(avatarFileName))
                    {
                        student.Avatar = avatarFileName;
                    }
                }

                // Save or update the student record
                studentService.InsertUpdate(student);

                // Refresh the grid
                BindGrid(studentService.GetAll());

                // Reset avatar file path
                avatarFilePath = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            var listStudents = new List<Student>();
            if (this.chkUnregisterMajor.Checked)
                listStudents = studentService.GetAllHasNoMajor();
            else
                listStudents = studentService.GetAll();
            BindGrid(listStudents);
        }

        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            // 1. Tạo một thể hiện (instance) mới của frmRegister
            frmRegister registerForm = new frmRegister();

            // 2. Hiển thị Form Đăng ký chuyên ngành
            registerForm.Show();

            // Tùy chọn: Nếu bạn muốn ẩn Form 1 khi mở Form đăng ký:
            // this.Hide(); 

            // Tùy chọn: Nếu bạn muốn đóng Form 1 và chỉ giữ Form đăng ký:
            // this.Close();
        }

      
    }
    }


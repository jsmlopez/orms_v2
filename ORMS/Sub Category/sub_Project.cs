using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;
using ORMS.UI.Forms.Crud;

namespace ORMS.UI.Sub_Category
{
    public partial class sub_Project : UserControl
    {
        private readonly IProjectService _projectService;

        public sub_Project(IProjectService projectService)
        {
            InitializeComponent();
            _projectService = projectService;
        }

        private void sub_Project_Load(object sender, EventArgs e)
        {
            LoadProjects();
        }

        private void LoadProjects()
        {
            BindProjectGrid(_projectService.GetAll());
        }

        private void BindProjectGrid(IEnumerable<ProjectDto> projects)
        {
            dgvProject.DataSource = projects.ToList();

            dgvProject.Columns["ProjectId"].Visible = false;

            dgvProject.Columns["ProjectName"].HeaderText = "Project Name";
            dgvProject.Columns["ProjectCode"].HeaderText = "Project Code";
            dgvProject.Columns["ProjectAddress"].HeaderText = "Address";
            dgvProject.Columns["IsActive"].HeaderText = "Active";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new crud_Project(_projectService);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProjects();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProject.CurrentRow is null)
            {
                MessageBox.Show("Please select a project to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int projectId = (int)dgvProject.CurrentRow.Cells["ProjectId"].Value;

            using var form = new crud_Project(_projectService, projectId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProjects();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProject.CurrentRow == null)
            {
                MessageBox.Show("Please select a project to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int projectId = (int)dgvProject.CurrentRow.Cells["ProjectId"].Value;
            string projectName = dgvProject.CurrentRow.Cells["ProjectName"].Value.ToString();

            var confirm = MessageBox.Show($"Delete project '{projectName}'? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _projectService.Delete(projectId);
                LoadProjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete project: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim();

            var projects = string.IsNullOrEmpty(filter)
                ? _projectService.GetAll()
                : _projectService.GetAll().Where(p =>
                    p.ProjectName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    p.ProjectCode.Contains(filter, StringComparison.OrdinalIgnoreCase));

            BindProjectGrid(projects);
        }
    }
}
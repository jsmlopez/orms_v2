
using ORMS.Application.DTO;
using ORMS.Application.Interfaces;

namespace ORMS.UI.Forms.Crud
{
    public partial class crud_Project : Form
    {
        private readonly IProjectService _projectService;
        private readonly int? _editingProjectId;

        public crud_Project(IProjectService projectService, int? projectId = null)
        {
            InitializeComponent();
            _projectService = projectService;
            _editingProjectId = projectId;

            this.Text = _editingProjectId is null ? "Add Project" : "Edit Project";
        }

        private void crud_Project_Load(object sender, EventArgs e)
        {
            if (_editingProjectId != null)
            {
                LoadExistingProject(_editingProjectId.Value);
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }
        private void LoadExistingProject(int projectId)
        {
            var project = _projectService.GetById(projectId);
            if (project is null)
            {
                MessageBox.Show("Project not found. It may have been deleted.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtProjectName.Text = project.ProjectName;
            txtProjectCode.Text = project.ProjectCode;
            txtProjectAddress.Text = project.ProjectAddress;
            chkIsActive.Checked = project.IsActive;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var projectDto = new ProjectDto
            {
                ProjectId = _editingProjectId ?? 0,
                ProjectName = txtProjectName.Text.Trim(),
                ProjectCode = txtProjectCode.Text.Trim(),
                ProjectAddress = txtProjectAddress.Text.Trim(),
                IsActive = chkIsActive.Checked
            };

            try
            {
                if (_editingProjectId is null)
                    _projectService.Add(projectDto);
                else
                    _projectService.Update(projectDto);

                DialogResult = DialogResult.OK;
                Close();

            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save project: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        } 
    }
}

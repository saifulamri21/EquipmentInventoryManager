using Puloks.EquipmentInventory.App.Services;
using Puloks.EquipmentInventory.Data;
using Puloks.EquipmentInventory.Core.Models;

namespace Puloks.EquipmentInventory.App.Controls;

/// <summary>
/// Control for managing equipment list with search and filtering
/// </summary>
public partial class EquipmentListControl : UserControl
{
    private readonly InventoryDbContext _context;
    private readonly EquipmentService _equipmentService;
    private DataGridView? equipmentDataGrid;
    private TextBox? searchTextBox;
    private ComboBox? categoryFilterCombo;
    private ComboBox? locationFilterCombo;
    private ComboBox? statusFilterCombo;
    private Button? addButton;
    private Button? editButton;
    private Button? deleteButton;
    private Button? refreshButton;
    private List<Equipment> currentEquipment = new();

    public EquipmentListControl(InventoryDbContext context)
    {
        _context = context;
        _equipmentService = new EquipmentService(context);
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.White;
        this.Dock = DockStyle.Fill;

        // Main panel
        var mainPanel = new Panel();
        mainPanel.Dock = DockStyle.Fill;
        mainPanel.Padding = new Padding(10);

        // Title
        var titleLabel = new Label();
        titleLabel.Text = "Equipment Management";
        titleLabel.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
        titleLabel.AutoSize = true;
        titleLabel.ForeColor = Color.FromArgb(51, 102, 153);

        // Toolbar
        var toolbarPanel = new Panel();
        toolbarPanel.Dock = DockStyle.Top;
        toolbarPanel.Height = 80;
        toolbarPanel.Padding = new Padding(0, 10, 0, 10);

        // Search box
        var searchLabel = new Label();
        searchLabel.Text = "Search:";
        searchLabel.Location = new Point(10, 10);
        searchLabel.AutoSize = true;

        searchTextBox = new TextBox();
        searchTextBox.Location = new Point(70, 10);
        searchTextBox.Width = 200;
        searchTextBox.Height = 24;
        searchTextBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchEquipment(); };

        // Category filter
        var categoryLabel = new Label();
        categoryLabel.Text = "Category:";
        categoryLabel.Location = new Point(280, 10);
        categoryLabel.AutoSize = true;

        categoryFilterCombo = new ComboBox();
        categoryFilterCombo.Location = new Point(350, 10);
        categoryFilterCombo.Width = 120;
        categoryFilterCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryFilterCombo.SelectedIndexChanged += (s, e) => SearchEquipment();

        // Location filter
        var locationLabel = new Label();
        locationLabel.Text = "Location:";
        locationLabel.Location = new Point(480, 10);
        locationLabel.AutoSize = true;

        locationFilterCombo = new ComboBox();
        locationFilterCombo.Location = new Point(550, 10);
        locationFilterCombo.Width = 120;
        locationFilterCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        locationFilterCombo.SelectedIndexChanged += (s, e) => SearchEquipment();

        // Status filter
        var statusLabel = new Label();
        statusLabel.Text = "Status:";
        statusLabel.Location = new Point(680, 10);
        statusLabel.AutoSize = true;

        statusFilterCombo = new ComboBox();
        statusFilterCombo.Location = new Point(730, 10);
        statusFilterCombo.Width = 120;
        statusFilterCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        statusFilterCombo.Items.AddRange(new[] { "", "Available", "Borrowed", "UnderMaintenance", "InUse", "Lost", "Damaged", "Retired" });
        statusFilterCombo.SelectedIndexChanged += (s, e) => SearchEquipment();

        // Buttons
        addButton = new Button();
        addButton.Text = "Add Equipment";
        addButton.Location = new Point(10, 45);
        addButton.Width = 100;
        addButton.Click += (s, e) => ShowAddForm();

        editButton = new Button();
        editButton.Text = "Edit";
        editButton.Location = new Point(120, 45);
        editButton.Width = 80;
        editButton.Click += (s, e) => ShowEditForm();

        deleteButton = new Button();
        deleteButton.Text = "Archive";
        deleteButton.Location = new Point(210, 45);
        deleteButton.Width = 80;
        deleteButton.Click += (s, e) => ArchiveEquipment();

        refreshButton = new Button();
        refreshButton.Text = "Refresh";
        refreshButton.Location = new Point(300, 45);
        refreshButton.Width = 80;
        refreshButton.Click += (s, e) => LoadData();

        toolbarPanel.Controls.Add(searchLabel);
        toolbarPanel.Controls.Add(searchTextBox);
        toolbarPanel.Controls.Add(categoryLabel);
        toolbarPanel.Controls.Add(categoryFilterCombo);
        toolbarPanel.Controls.Add(locationLabel);
        toolbarPanel.Controls.Add(locationFilterCombo);
        toolbarPanel.Controls.Add(statusLabel);
        toolbarPanel.Controls.Add(statusFilterCombo);
        toolbarPanel.Controls.Add(addButton);
        toolbarPanel.Controls.Add(editButton);
        toolbarPanel.Controls.Add(deleteButton);
        toolbarPanel.Controls.Add(refreshButton);

        // Data grid
        equipmentDataGrid = new DataGridView();
        equipmentDataGrid.Dock = DockStyle.Fill;
        equipmentDataGrid.AllowUserToAddRows = false;
        equipmentDataGrid.AllowUserToDeleteRows = false;
        equipmentDataGrid.ReadOnly = true;
        equipmentDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        equipmentDataGrid.MultiSelect = false;
        equipmentDataGrid.DoubleClick += (s, e) => ShowEditForm();

        // Configure grid columns
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Visible = false });
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EquipmentCode", HeaderText = "Code", Width = 100 });
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Name", Width = 150 });
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CategoryName", HeaderText = "Category", Width = 100 });
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LocationName", HeaderText = "Location", Width = 100 });
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Status", Width = 100 });
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Brand", HeaderText = "Brand", Width = 80 });
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Model", HeaderText = "Model", Width = 80 });
        equipmentDataGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AssignedPerson", HeaderText = "Assigned To", Width = 100 });

        // Add controls to main panel
        var toolbarContainer = new Panel();
        toolbarContainer.Dock = DockStyle.Top;
        toolbarContainer.Height = 90;
        toolbarContainer.Controls.Add(titleLabel);
        toolbarContainer.Controls.Add(toolbarPanel);

        mainPanel.Controls.Add(equipmentDataGrid);
        mainPanel.Controls.Add(toolbarContainer);

        this.Controls.Add(mainPanel);
        this.ResumeLayout(false);
    }

    private async void LoadData()
    {
        try
        {
            currentEquipment = await _equipmentService.GetAllActiveEquipmentAsync();

            // Load categories
            var categories = await _equipmentService.GetCategoriesAsync();
            categoryFilterCombo.Items.Clear();
            categoryFilterCombo.Items.Add("");
            foreach (var cat in categories)
                categoryFilterCombo.Items.Add(cat.Name);

            // Load locations
            var locations = await _equipmentService.GetLocationsAsync();
            locationFilterCombo.Items.Clear();
            locationFilterCombo.Items.Add("");
            foreach (var loc in locations)
                locationFilterCombo.Items.Add(loc.Name);

            RefreshGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading data: {ex.Message}", "Error");
        }
    }

    private async void SearchEquipment()
    {
        try
        {
            var searchTerm = searchTextBox?.Text ?? "";
            int? categoryId = null;
            int? locationId = null;
            string? status = null;

            // Get category ID
            if (categoryFilterCombo?.SelectedIndex > 0)
            {
                var categories = await _equipmentService.GetCategoriesAsync();
                var selected = categories.FirstOrDefault(c => c.Name == categoryFilterCombo.SelectedItem?.ToString());
                if (selected != null)
                    categoryId = selected.Id;
            }

            // Get location ID
            if (locationFilterCombo?.SelectedIndex > 0)
            {
                var locations = await _equipmentService.GetLocationsAsync();
                var selected = locations.FirstOrDefault(l => l.Name == locationFilterCombo.SelectedItem?.ToString());
                if (selected != null)
                    locationId = selected.Id;
            }

            status = statusFilterCombo?.SelectedIndex > 0 ? statusFilterCombo.SelectedItem?.ToString() : null;

            currentEquipment = await _equipmentService.SearchEquipmentAsync(searchTerm, categoryId, locationId, status);
            RefreshGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error searching: {ex.Message}", "Error");
        }
    }

    private void RefreshGrid()
    {
        if (equipmentDataGrid == null) return;
        equipmentDataGrid.DataSource = null;
        equipmentDataGrid.DataSource = currentEquipment.Select(e => new
        {
            e.Id,
            e.EquipmentCode,
            e.Name,
            CategoryName = e.Category?.Name,
            LocationName = e.Location?.Name,
            e.Status,
            e.Brand,
            e.Model,
            e.AssignedPerson
        }).ToList();
    }

    private void ShowAddForm()
    {
        var form = new EquipmentForm(_context, null);
        if (form.ShowDialog() == DialogResult.OK)
            LoadData();
    }

    private void ShowEditForm()
    {
        if (equipmentDataGrid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select an equipment to edit.", "Info");
            return;
        }

        var selectedRow = equipmentDataGrid.SelectedRows[0];
        var id = (int)selectedRow.Cells["Id"].Value;
        var equipment = currentEquipment.FirstOrDefault(e => e.Id == id);

        if (equipment != null)
        {
            var form = new EquipmentForm(_context, equipment);
            if (form.ShowDialog() == DialogResult.OK)
                LoadData();
        }
    }

    private async void ArchiveEquipment()
    {
        if (equipmentDataGrid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select an equipment to archive.", "Info");
            return;
        }

        if (MessageBox.Show("Are you sure you want to archive this equipment?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            try
            {
                var selectedRow = equipmentDataGrid.SelectedRows[0];
                var id = (int)selectedRow.Cells["Id"].Value;
                await _equipmentService.ArchiveEquipmentAsync(id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error archiving equipment: {ex.Message}", "Error");
            }
        }
    }
}

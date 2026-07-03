using Puloks.EquipmentInventory.App.Services;
using Puloks.EquipmentInventory.Core.Models;
using Puloks.EquipmentInventory.Data;

namespace Puloks.EquipmentInventory.App;

/// <summary>
/// Form for adding and editing equipment
/// </summary>
public partial class EquipmentForm : Form
{
    private readonly InventoryDbContext _context;
    private readonly EquipmentService _equipmentService;
    private readonly Equipment? _equipment;
    private TextBox? nameTextBox;
    private TextBox? brandTextBox;
    private TextBox? modelTextBox;
    private TextBox? assetNumberTextBox;
    private TextBox? serialNumberTextBox;
    private TextBox? assignedPersonTextBox;
    private ComboBox? categoryComboBox;
    private ComboBox? locationComboBox;
    private ComboBox? statusComboBox;
    private DateTimePicker? purchaseDatePicker;
    private NumericUpDown? purchasePriceNumeric;
    private DateTimePicker? warrantyDatePicker;
    private TextBox? notesTextBox;
    private Button? saveButton;
    private Button? cancelButton;

    public EquipmentForm(InventoryDbContext context, Equipment? equipment)
    {
        _context = context;
        _equipmentService = new EquipmentService(context);
        _equipment = equipment;
        InitializeComponent();
        LoadForm();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.Text = _equipment == null ? "Add Equipment" : $"Edit Equipment - {_equipment.EquipmentCode}";
        this.Size = new Size(700, 800);
        this.StartPosition = FormStartPosition.CenterParent;
        this.Font = new Font("Segoe UI", 9f);

        // Main panel with scroll
        var mainPanel = new Panel();
        mainPanel.Dock = DockStyle.Fill;
        mainPanel.AutoScroll = true;
        mainPanel.Padding = new Padding(20);

        // Title
        var titleLabel = new Label();
        titleLabel.Text = _equipment == null ? "Add New Equipment" : "Edit Equipment";
        titleLabel.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        titleLabel.AutoSize = true;
        titleLabel.ForeColor = Color.FromArgb(51, 102, 153);
        titleLabel.Location = new Point(20, 20);

        // Form elements
        var y = 70;
        const int labelWidth = 150;
        const int fieldWidth = 400;

        // Name
        AddLabel(mainPanel, "Name:", 20, y, labelWidth);
        nameTextBox = AddTextBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        y += 35;

        // Equipment Code (read-only)
        AddLabel(mainPanel, "Equipment Code:", 20, y, labelWidth);
        var codeTextBox = AddTextBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        codeTextBox.ReadOnly = true;
        if (_equipment != null)
            codeTextBox.Text = _equipment.EquipmentCode;
        y += 35;

        // Category
        AddLabel(mainPanel, "Category:", 20, y, labelWidth);
        categoryComboBox = AddComboBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        y += 35;

        // Location
        AddLabel(mainPanel, "Location:", 20, y, labelWidth);
        locationComboBox = AddComboBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        y += 35;

        // Status
        AddLabel(mainPanel, "Status:", 20, y, labelWidth);
        statusComboBox = AddComboBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        statusComboBox.Items.AddRange(new[] { "Available", "Borrowed", "InUse", "UnderMaintenance", "Lost", "Damaged", "Retired" });
        y += 35;

        // Brand
        AddLabel(mainPanel, "Brand:", 20, y, labelWidth);
        brandTextBox = AddTextBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        y += 35;

        // Model
        AddLabel(mainPanel, "Model:", 20, y, labelWidth);
        modelTextBox = AddTextBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        y += 35;

        // Asset Number
        AddLabel(mainPanel, "Asset Number:", 20, y, labelWidth);
        assetNumberTextBox = AddTextBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        y += 35;

        // Serial Number
        AddLabel(mainPanel, "Serial Number:", 20, y, labelWidth);
        serialNumberTextBox = AddTextBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        y += 35;

        // Assigned Person
        AddLabel(mainPanel, "Assigned Person:", 20, y, labelWidth);
        assignedPersonTextBox = AddTextBox(mainPanel, 20 + labelWidth, y, fieldWidth);
        y += 35;

        // Purchase Date
        AddLabel(mainPanel, "Purchase Date:", 20, y, labelWidth);
        purchaseDatePicker = new DateTimePicker();
        purchaseDatePicker.Location = new Point(20 + labelWidth, y);
        purchaseDatePicker.Width = fieldWidth;
        purchaseDatePicker.Format = DateTimePickerFormat.Short;
        mainPanel.Controls.Add(purchaseDatePicker);
        y += 35;

        // Purchase Price
        AddLabel(mainPanel, "Purchase Price:", 20, y, labelWidth);
        purchasePriceNumeric = new NumericUpDown();
        purchasePriceNumeric.Location = new Point(20 + labelWidth, y);
        purchasePriceNumeric.Width = fieldWidth;
        purchasePriceNumeric.DecimalPlaces = 2;
        purchasePriceNumeric.Maximum = 999999;
        mainPanel.Controls.Add(purchasePriceNumeric);
        y += 35;

        // Warranty Expiry Date
        AddLabel(mainPanel, "Warranty Expiry:", 20, y, labelWidth);
        warrantyDatePicker = new DateTimePicker();
        warrantyDatePicker.Location = new Point(20 + labelWidth, y);
        warrantyDatePicker.Width = fieldWidth;
        warrantyDatePicker.Format = DateTimePickerFormat.Short;
        mainPanel.Controls.Add(warrantyDatePicker);
        y += 35;

        // Notes
        AddLabel(mainPanel, "Notes:", 20, y, labelWidth);
        notesTextBox = new TextBox();
        notesTextBox.Location = new Point(20 + labelWidth, y);
        notesTextBox.Width = fieldWidth;
        notesTextBox.Height = 100;
        notesTextBox.Multiline = true;
        notesTextBox.ScrollBars = ScrollBars.Vertical;
        mainPanel.Controls.Add(notesTextBox);
        y += 120;

        // Buttons
        saveButton = new Button();
        saveButton.Text = "Save";
        saveButton.Width = 100;
        saveButton.Height = 35;
        saveButton.Location = new Point(20 + labelWidth, y);
        saveButton.Click += SaveButton_Click;

        cancelButton = new Button();
        cancelButton.Text = "Cancel";
        cancelButton.Width = 100;
        cancelButton.Height = 35;
        cancelButton.Location = new Point(20 + labelWidth + 110, y);
        cancelButton.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

        mainPanel.Controls.Add(titleLabel);
        mainPanel.Controls.Add(saveButton);
        mainPanel.Controls.Add(cancelButton);

        this.Controls.Add(mainPanel);
        this.ResumeLayout(false);
    }

    private Label AddLabel(Panel parent, string text, int x, int y, int width)
    {
        var label = new Label();
        label.Text = text;
        label.Location = new Point(x, y);
        label.Width = width;
        label.Height = 23;
        label.TextAlign = ContentAlignment.MiddleLeft;
        parent.Controls.Add(label);
        return label;
    }

    private TextBox AddTextBox(Panel parent, int x, int y, int width)
    {
        var textBox = new TextBox();
        textBox.Location = new Point(x, y);
        textBox.Width = width;
        textBox.Height = 23;
        parent.Controls.Add(textBox);
        return textBox;
    }

    private ComboBox AddComboBox(Panel parent, int x, int y, int width)
    {
        var comboBox = new ComboBox();
        comboBox.Location = new Point(x, y);
        comboBox.Width = width;
        comboBox.Height = 23;
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        parent.Controls.Add(comboBox);
        return comboBox;
    }

    private async void LoadForm()
    {
        try
        {
            // Load categories
            var categories = await _equipmentService.GetCategoriesAsync();
            categoryComboBox.Items.Clear();
            foreach (var cat in categories)
                categoryComboBox.Items.Add(cat);
            categoryComboBox.DisplayMember = "Name";
            categoryComboBox.ValueMember = "Id";

            // Load locations
            var locations = await _equipmentService.GetLocationsAsync();
            locationComboBox.Items.Clear();
            foreach (var loc in locations)
                locationComboBox.Items.Add(loc);
            locationComboBox.DisplayMember = "Name";
            locationComboBox.ValueMember = "Id";

            // Load values if editing
            if (_equipment != null)
            {
                nameTextBox!.Text = _equipment.Name;
                brandTextBox!.Text = _equipment.Brand ?? "";
                modelTextBox!.Text = _equipment.Model ?? "";
                assetNumberTextBox!.Text = _equipment.AssetNumber ?? "";
                serialNumberTextBox!.Text = _equipment.SerialNumber ?? "";
                assignedPersonTextBox!.Text = _equipment.AssignedPerson ?? "";
                statusComboBox!.SelectedItem = _equipment.Status.ToString();
                if (_equipment.PurchaseDate.HasValue)
                    purchaseDatePicker!.Value = _equipment.PurchaseDate.Value;
                if (_equipment.PurchasePrice.HasValue)
                    purchasePriceNumeric!.Value = (decimal)_equipment.PurchasePrice.Value;
                if (_equipment.WarrantyExpiryDate.HasValue)
                    warrantyDatePicker!.Value = _equipment.WarrantyExpiryDate.Value;
                notesTextBox!.Text = _equipment.Notes ?? "";

                // Set selected categories and locations
                categoryComboBox!.SelectedValue = _equipment.CategoryId;
                locationComboBox!.SelectedValue = _equipment.LocationId;
            }
            else
            {
                purchaseDatePicker!.Value = DateTime.Now;
                warrantyDatePicker!.Value = DateTime.Now.AddYears(1);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading form: {ex.Message}", "Error");
        }
    }

    private async void SaveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Equipment name is required.", "Validation Error");
                return;
            }

            if (categoryComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Category is required.", "Validation Error");
                return;
            }

            if (locationComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Location is required.", "Validation Error");
                return;
            }

            var category = (Category)categoryComboBox.SelectedItem!;
            var location = (Location)locationComboBox.SelectedItem!;

            if (_equipment == null)
            {
                // Add new equipment
                var newEquipment = new Equipment
                {
                    EquipmentCode = "TEMP", // Will be replaced by service
                    Name = nameTextBox.Text,
                    Brand = brandTextBox.Text ?? "",
                    Model = modelTextBox.Text ?? "",
                    AssetNumber = assetNumberTextBox.Text,
                    SerialNumber = serialNumberTextBox.Text,
                    AssignedPerson = assignedPersonTextBox.Text,
                    CategoryId = category.Id,
                    LocationId = location.Id,
                    Status = Enum.Parse<EquipmentStatus>(statusComboBox.SelectedItem?.ToString() ?? "Available"),
                    PurchaseDate = purchaseDatePicker.Value,
                    PurchasePrice = purchasePriceNumeric.Value > 0 ? (decimal)purchasePriceNumeric.Value : null,
                    WarrantyExpiryDate = warrantyDatePicker.Value,
                    Notes = notesTextBox.Text ?? ""
                };

                await _equipmentService.AddEquipmentAsync(newEquipment);
                MessageBox.Show("Equipment added successfully.", "Success");
            }
            else
            {
                // Update existing equipment
                _equipment.Name = nameTextBox.Text;
                _equipment.Brand = brandTextBox.Text;
                _equipment.Model = modelTextBox.Text;
                _equipment.AssetNumber = assetNumberTextBox.Text;
                _equipment.SerialNumber = serialNumberTextBox.Text;
                _equipment.AssignedPerson = assignedPersonTextBox.Text;
                _equipment.CategoryId = category.Id;
                _equipment.LocationId = location.Id;
                _equipment.Status = Enum.Parse<EquipmentStatus>(statusComboBox.SelectedItem.ToString() ?? "Available");
                _equipment.PurchaseDate = purchaseDatePicker.Value;
                _equipment.PurchasePrice = purchasePriceNumeric.Value > 0 ? (decimal)purchasePriceNumeric.Value : null;
                _equipment.WarrantyExpiryDate = warrantyDatePicker.Value;
                _equipment.Notes = notesTextBox.Text;

                await _equipmentService.UpdateEquipmentAsync(_equipment);
                MessageBox.Show("Equipment updated successfully.", "Success");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (ValidationException ex)
        {
            MessageBox.Show(ex.Message, "Validation Error");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving equipment: {ex.Message}", "Error");
        }
    }
}

public partial class EquipmentForm { }

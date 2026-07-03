using Puloks.EquipmentInventory.App.Services;
using Puloks.EquipmentInventory.Data;

namespace Puloks.EquipmentInventory.App.Controls;

/// <summary>
/// Dashboard control showing equipment summary and statistics
/// </summary>
public partial class DashboardControl : UserControl
{
    private readonly InventoryDbContext _context;
    private readonly DashboardService _dashboardService;
    private Label? totalLabel;
    private Label? availableLabel;
    private Label? borrowedLabel;
    private Label? maintenanceLabel;
    private Label? overdueReturnsLabel;
    private Label? overdueMaintenanceLabel;
    private Panel? statsPanel;

    public DashboardControl(InventoryDbContext context)
    {
        _context = context;
        _dashboardService = new DashboardService(context);
        InitializeComponent();
        LoadDashboard();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.White;
        this.Dock = DockStyle.Fill;

        // Main panel with padding
        var mainPanel = new Panel();
        mainPanel.Dock = DockStyle.Fill;
        mainPanel.Padding = new Padding(20);
        mainPanel.AutoScroll = true;

        // Title
        var titleLabel = new Label();
        titleLabel.Text = "Dashboard";
        titleLabel.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        titleLabel.AutoSize = true;
        titleLabel.ForeColor = Color.FromArgb(51, 102, 153);
        titleLabel.Margin = new Padding(0, 0, 0, 20);

        // Stats panel
        statsPanel = new Panel();
        statsPanel.Dock = DockStyle.Top;
        statsPanel.Height = 200;
        statsPanel.AutoScroll = false;

        // Create stat cards
        totalLabel = CreateStatCard("Total Equipment", "0", 10, 10, Color.FromArgb(100, 150, 200));
        availableLabel = CreateStatCard("Available", "0", 210, 10, Color.FromArgb(100, 200, 100));
        borrowedLabel = CreateStatCard("Borrowed", "0", 410, 10, Color.FromArgb(200, 150, 100));
        maintenanceLabel = CreateStatCard("Under Maintenance", "0", 610, 10, Color.FromArgb(200, 100, 100));
        overdueReturnsLabel = CreateStatCard("Overdue Returns", "0", 10, 110, Color.FromArgb(200, 100, 100));
        overdueMaintenanceLabel = CreateStatCard("Overdue Maintenance", "0", 210, 110, Color.FromArgb(200, 100, 100));

        statsPanel.Controls.Add(totalLabel);
        statsPanel.Controls.Add(availableLabel);
        statsPanel.Controls.Add(borrowedLabel);
        statsPanel.Controls.Add(maintenanceLabel);
        statsPanel.Controls.Add(overdueReturnsLabel);
        statsPanel.Controls.Add(overdueMaintenanceLabel);

        mainPanel.Controls.Add(statsPanel);
        mainPanel.Controls.Add(titleLabel);

        this.Controls.Add(mainPanel);
        this.ResumeLayout(false);
    }

    private Label CreateStatCard(string title, string value, int x, int y, Color accentColor)
    {
        var cardPanel = new Panel();
        cardPanel.Location = new Point(x, y);
        cardPanel.Size = new Size(190, 90);
        cardPanel.BackColor = Color.White;
        cardPanel.BorderStyle = BorderStyle.FixedSingle;
        cardPanel.ForeColor = Color.Black;

        var titleLabel = new Label();
        titleLabel.Text = title;
        titleLabel.Font = new Font("Segoe UI", 9f);
        titleLabel.ForeColor = Color.Gray;
        titleLabel.Bounds = new Rectangle(10, 10, 170, 20);
        titleLabel.AutoSize = false;

        var valueLabel = new Label();
        valueLabel.Text = value;
        valueLabel.Font = new Font("Segoe UI", 24f, FontStyle.Bold);
        valueLabel.ForeColor = accentColor;
        valueLabel.Bounds = new Rectangle(10, 35, 170, 45);
        valueLabel.AutoSize = false;
        valueLabel.TextAlign = ContentAlignment.MiddleCenter;

        cardPanel.Controls.Add(titleLabel);
        cardPanel.Controls.Add(valueLabel);

        statsPanel?.Controls.Add(cardPanel);
        return valueLabel;
    }

    private async void LoadDashboard()
    {
        try
        {
            var stats = await _dashboardService.GetDashboardSummaryAsync();

            if (totalLabel != null) totalLabel.Text = stats.TotalEquipment.ToString();
            if (availableLabel != null) availableLabel.Text = stats.AvailableEquipment.ToString();
            if (borrowedLabel != null) borrowedLabel.Text = stats.BorrowedEquipment.ToString();
            if (maintenanceLabel != null) maintenanceLabel.Text = stats.UnderMaintenanceEquipment.ToString();
            if (overdueReturnsLabel != null) overdueReturnsLabel.Text = stats.OverdueReturns.ToString();
            if (overdueMaintenanceLabel != null) overdueMaintenanceLabel.Text = stats.OverdueMaintenanceCount.ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error");
        }
    }
}

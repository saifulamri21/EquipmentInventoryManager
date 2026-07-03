using Puloks.EquipmentInventory.App.Controls;

namespace Puloks.EquipmentInventory.App;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private SplitContainer mainSplitContainer;
    private Panel navigationPanel;
    private Panel contentPanel;
    private Button dashboardButton;
    private Button equipmentButton;
    private Button borrowReturnButton;
    private Button maintenanceButton;
    private Button importExportButton;
    private Button settingsButton;
    private Button aboutButton;
    private Label titleLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // Main form
        this.Text = "Puloks Equipment Inventory Manager";
        this.Size = new System.Drawing.Size(1200, 700);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9f);
        this.BackColor = Color.White;

        // Main split container
        mainSplitContainer = new SplitContainer();
        mainSplitContainer.Dock = DockStyle.Fill;
        mainSplitContainer.SplitterDistance = 200;
        mainSplitContainer.FixedPanel = FixedPanel.Panel1;

        // Navigation panel
        navigationPanel = new Panel();
        navigationPanel.Dock = DockStyle.Fill;
        navigationPanel.BackColor = Color.FromArgb(240, 240, 240);
        navigationPanel.Padding = new Padding(5);

        // Title label
        titleLabel = new Label();
        titleLabel.Text = "Puloks";
        titleLabel.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        titleLabel.Dock = DockStyle.Top;
        titleLabel.Height = 40;
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        titleLabel.ForeColor = Color.FromArgb(51, 102, 153);

        // Navigation buttons
        dashboardButton = CreateNavButton("📊 Dashboard", 50);
        equipmentButton = CreateNavButton("📦 Equipment", 100);
        borrowReturnButton = CreateNavButton("🔄 Borrow/Return", 150);
        maintenanceButton = CreateNavButton("🔧 Maintenance", 200);
        importExportButton = CreateNavButton("📤 Import/Export", 250);
        settingsButton = CreateNavButton("⚙️ Settings", 300);
        aboutButton = CreateNavButton("ℹ️ About", 350);

        // Add click handlers
        dashboardButton.Click += (s, e) => ShowDashboard();
        equipmentButton.Click += (s, e) => ShowEquipmentManagement();
        borrowReturnButton.Click += (s, e) => MessageBox.Show("Borrow/Return - Coming in Phase 3");
        maintenanceButton.Click += (s, e) => MessageBox.Show("Maintenance - Coming in Phase 3");
        importExportButton.Click += (s, e) => MessageBox.Show("Import/Export - Coming in Phase 3");
        settingsButton.Click += (s, e) => MessageBox.Show("Settings - Coming in Phase 3");
        aboutButton.Click += (s, e) => ShowAbout();

        navigationPanel.Controls.Add(titleLabel);
        navigationPanel.Controls.Add(dashboardButton);
        navigationPanel.Controls.Add(equipmentButton);
        navigationPanel.Controls.Add(borrowReturnButton);
        navigationPanel.Controls.Add(maintenanceButton);
        navigationPanel.Controls.Add(importExportButton);
        navigationPanel.Controls.Add(settingsButton);
        navigationPanel.Controls.Add(aboutButton);

        mainSplitContainer.Panel1.Controls.Add(navigationPanel);

        // Content panel
        contentPanel = new Panel();
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.BackColor = Color.White;
        mainSplitContainer.Panel2.Controls.Add(contentPanel);

        this.Controls.Add(mainSplitContainer);
    }

    private Button CreateNavButton(string text, int top)
    {
        var button = new Button();
        button.Text = text;
        button.Width = 190;
        button.Height = 40;
        button.Top = top;
        button.Left = 5;
        button.BackColor = Color.White;
        button.ForeColor = Color.FromArgb(51, 102, 153);
        button.Font = new Font("Segoe UI", 10f);
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
        button.FlatAppearance.BorderSize = 1;
        button.Cursor = Cursors.Hand;

        button.MouseEnter += (s, e) =>
        {
            button.BackColor = Color.FromArgb(230, 240, 250);
        };

        button.MouseLeave += (s, e) =>
        {
            button.BackColor = Color.White;
        };

        return button;
    }

    private void ShowDashboard()
    {
        contentPanel.Controls.Clear();
        var dashboard = new DashboardControl(_context);
        dashboard.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(dashboard);
    }

    private void ShowEquipmentManagement()
    {
        contentPanel.Controls.Clear();
        var equipmentList = new EquipmentListControl(_context);
        equipmentList.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(equipmentList);
    }

    private void ShowAbout()
    {
        MessageBox.Show(
            "Puloks Equipment Inventory Manager\n\n" +
            "Version 0.1.0\n\n" +
            "A comprehensive solution for managing equipment inventory, " +
            "tracking borrowing activities, scheduling maintenance, and " +
            "maintaining audit logs.\n\n" +
            "© 2026 Puloks. All Rights Reserved.",
            "About");
    }
}

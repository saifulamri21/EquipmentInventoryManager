using Puloks.EquipmentInventory.Data;

namespace Puloks.EquipmentInventory.App;

/// <summary>
/// Main application form
/// </summary>
public partial class MainForm : Form
{
    private readonly InventoryDbContext _context;

    public MainForm(InventoryDbContext context)
    {
        _context = context;
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ShowDashboard();
    }
}

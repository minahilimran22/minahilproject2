using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Minahil_project_2
{
    public partial class Form1 : Form
    {
        private readonly MenuItemService _menuService = new MenuItemService();
        private readonly OrderService _orderService = new OrderService();

        private List<MenuItemModel> _allItems = new List<MenuItemModel>();
        private readonly List<BillLine> _bill = new List<BillLine>();
        private MenuItemModel _selectedItem;
        private int _invoiceNo;
        private bool _loadingCategories;

        private class BillLine
        {
            public int Id;
            public string Name;
            public float Price;
            public int Qty;
            public float Disc;
            public float Total { get { return Price * Qty - Disc; } }
        }

        // ---- controls ----
        private TextBox txtInvoice, txtTable, txtSearch, txtSelected, txtPrice, txtLineTotal;
        private DateTimePicker dtpDate;
        private ComboBox cmbCategory;
        private DataGridView gridMenu, gridBill;
        private NumericUpDown nudQty, nudDiscount;
        private Button btnSearch, btnAdd, btnClear, btnHold, btnCancel;
        private Label lblSubtotal, lblDiscount, lblGrand;
        private ToolStripStatusLabel stStatus, stItems;

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadMenu();
            NewOrder();
        }

        // =========================================================
        //  UI BUILDING
        // =========================================================
        private Label MakeLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true };
        }

        private TextBox MakeReadOnlyBox(int x, int y, int w)
        {
            return new TextBox { Location = new Point(x, y), Width = w, ReadOnly = true, BackColor = Color.Gainsboro };
        }

        private DataGridView MakeGrid(int x, int y, int w, int h)
        {
            DataGridView g = new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            return g;
        }

        private void BuildUi()
        {
            Text = "Restaurant Management & Invoice System";
            ClientSize = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "Restaurant Management & POS Billing System",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                Location = new Point(20, 8),
                AutoSize = true
            };
            Controls.Add(title);

            // ---------- Order details ----------
            GroupBox gbOrder = new GroupBox { Text = "Order Details", Location = new Point(15, 50), Size = new Size(1070, 65) };
            txtInvoice = MakeReadOnlyBox(95, 25, 110);
            dtpDate = new DateTimePicker { Location = new Point(275, 25), Width = 130, Format = DateTimePickerFormat.Short };
            txtTable = new TextBox { Location = new Point(560, 25), Width = 220 };
            gbOrder.Controls.AddRange(new Control[]
            {
                MakeLabel("Invoice No:", 15, 28), txtInvoice,
                MakeLabel("Date:", 230, 28), dtpDate,
                MakeLabel("Table / Customer:", 440, 28), txtTable
            });
            Controls.Add(gbOrder);

            // ---------- Menu items ----------
            GroupBox gbMenu = new GroupBox { Text = "Available Menu Items", Location = new Point(15, 125), Size = new Size(500, 540) };
            txtSearch = new TextBox { Location = new Point(95, 27), Width = 250 };
            btnSearch = new Button { Text = "Search", Location = new Point(360, 26), Size = new Size(90, 27) };
            cmbCategory = new ComboBox { Location = new Point(95, 65), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            gridMenu = MakeGrid(15, 105, 470, 420);
            gridMenu.Columns.Add("Id", "ID");
            gridMenu.Columns.Add("Name", "Item Name");
            gridMenu.Columns.Add("Category", "Category");
            gridMenu.Columns.Add("Price", "Price ($)");
            gridMenu.Columns[0].FillWeight = 20;
            gbMenu.Controls.AddRange(new Control[]
            {
                MakeLabel("Search Item:", 15, 30), txtSearch, btnSearch,
                MakeLabel("Category:", 15, 68), cmbCategory, gridMenu
            });
            Controls.Add(gbMenu);

            // ---------- Order item entry ----------
            GroupBox gbEntry = new GroupBox { Text = "Order Item Entry", Location = new Point(530, 125), Size = new Size(555, 150) };
            txtSelected = MakeReadOnlyBox(110, 27, 170);
            txtPrice = MakeReadOnlyBox(370, 27, 170);
            nudQty = new NumericUpDown { Location = new Point(110, 65), Width = 170, Minimum = 1, Maximum = 1000, Value = 1 };
            nudDiscount = new NumericUpDown { Location = new Point(390, 65), Width = 150, DecimalPlaces = 2, Increment = 0.5M, Minimum = 0, Maximum = 100000 };
            txtLineTotal = MakeReadOnlyBox(110, 103, 170);
            btnAdd = new Button { Text = "+ Add to Bill", Location = new Point(300, 100), Size = new Size(120, 32), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnClear = new Button { Text = "Clear Inputs", Location = new Point(430, 100), Size = new Size(110, 32) };
            gbEntry.Controls.AddRange(new Control[]
            {
                MakeLabel("Selected Item:", 15, 30), txtSelected,
                MakeLabel("Price ($):", 300, 30), txtPrice,
                MakeLabel("Quantity:", 15, 68), nudQty,
                MakeLabel("Discount ($):", 300, 68), nudDiscount,
                MakeLabel("Line Total ($):", 15, 106), txtLineTotal,
                btnAdd, btnClear
            });
            Controls.Add(gbEntry);

            // ---------- Current order invoice ----------
            GroupBox gbBill = new GroupBox { Text = "Current Order Invoice", Location = new Point(530, 285), Size = new Size(555, 380) };
            gridBill = MakeGrid(15, 28, 525, 190);
            gridBill.Columns.Add("Id", "Item ID");
            gridBill.Columns.Add("Name", "Item Name");
            gridBill.Columns.Add("Price", "Price ($)");
            gridBill.Columns.Add("Qty", "Qty");
            gridBill.Columns.Add("Disc", "Disc ($)");
            gridBill.Columns.Add("Total", "Total ($)");

            lblSubtotal = new Label { Location = new Point(430, 230), Size = new Size(100, 20), TextAlign = ContentAlignment.MiddleRight };
            lblDiscount = new Label { Location = new Point(430, 255), Size = new Size(100, 20), TextAlign = ContentAlignment.MiddleRight };
            Panel pnlGrand = new Panel { Location = new Point(250, 285), Size = new Size(290, 40), BorderStyle = BorderStyle.FixedSingle };
            pnlGrand.Controls.Add(new Label { Text = "GRAND TOTAL:", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(8, 8), AutoSize = true });
            lblGrand = new Label { Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(150, 8), Size = new Size(130, 22), TextAlign = ContentAlignment.MiddleRight };
            pnlGrand.Controls.Add(lblGrand);
            btnHold = new Button { Text = "Hold Order", Location = new Point(330, 335), Size = new Size(100, 32) };
            btnCancel = new Button { Text = "Cancel Order", Location = new Point(440, 335), Size = new Size(100, 32) };
            gbBill.Controls.AddRange(new Control[]
            {
                gridBill,
                MakeLabel("Subtotal:", 340, 232), lblSubtotal,
                MakeLabel("Discount:", 340, 257), lblDiscount,
                pnlGrand, btnHold, btnCancel
            });
            Controls.Add(gbBill);

            // ---------- Status bar ----------
            StatusStrip strip = new StatusStrip();
            stStatus = new ToolStripStatusLabel("Status: Ready");
            stItems = new ToolStripStatusLabel("Items in Bill: 0");
            strip.Items.Add(stStatus);
            strip.Items.Add(new ToolStripStatusLabel("|"));
            strip.Items.Add(new ToolStripStatusLabel("Database: RestaurantDB"));
            strip.Items.Add(new ToolStripStatusLabel("|"));
            strip.Items.Add(new ToolStripStatusLabel("User: manager"));
            strip.Items.Add(new ToolStripStatusLabel("|"));
            strip.Items.Add(stItems);
            Controls.Add(strip);

            // ---------- Events ----------
            btnSearch.Click += (s, e) => ApplyFilter();
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { ApplyFilter(); e.SuppressKeyPress = true; }
            };
            cmbCategory.SelectedIndexChanged += (s, e) => { if (!_loadingCategories) ApplyFilter(); };
            gridMenu.SelectionChanged += GridMenu_SelectionChanged;
            nudQty.ValueChanged += (s, e) => RecalcLine();
            nudDiscount.ValueChanged += (s, e) => RecalcLine();
            btnAdd.Click += (s, e) => AddToBill();
            btnClear.Click += (s, e) => ClearInputs();
            btnHold.Click += (s, e) => HoldOrder();
            btnCancel.Click += (s, e) => CancelOrder();
        }

        // =========================================================
        //  MENU LOADING / FILTERING
        // =========================================================
        private void LoadMenu()
        {
            try
            {
                _allItems = _menuService.GetAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load menu from database:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                stStatus.Text = "Status: Database error";
                return;
            }

            _loadingCategories = true;
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");
            foreach (string c in _allItems.Select(i => i.Getcategory()).Distinct().OrderBy(c => c))
            {
                cmbCategory.Items.Add(c);
            }
            cmbCategory.SelectedIndex = 0;
            _loadingCategories = false;

            ApplyFilter();
            stStatus.Text = "Status: Ready";
        }

        private void ApplyFilter()
        {
            string text = txtSearch.Text.Trim().ToLower();
            string category = cmbCategory.SelectedItem == null ? "All Categories" : cmbCategory.SelectedItem.ToString();

            gridMenu.Rows.Clear();
            foreach (MenuItemModel item in _allItems)
            {
                bool matchesText = text == "" ||
                                   (item.GetName() ?? "").ToLower().Contains(text) ||
                                   (item.Getcategory() ?? "").ToLower().Contains(text);
                bool matchesCategory = category == "All Categories" || item.Getcategory() == category;

                if (matchesText && matchesCategory)
                {
                    gridMenu.Rows.Add(item.Getid(), item.GetName(), item.Getcategory(), item.Getprice().ToString("0.00"));
                }
            }
        }

        private void GridMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (gridMenu.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(gridMenu.SelectedRows[0].Cells[0].Value);
            _selectedItem = _allItems.FirstOrDefault(i => i.Getid() == id);
            if (_selectedItem == null) return;

            txtSelected.Text = _selectedItem.GetName();
            txtPrice.Text = "$" + _selectedItem.Getprice().ToString("0.00");
            RecalcLine();
        }

        // =========================================================
        //  ORDER ENTRY
        // =========================================================
        private void RecalcLine()
        {
            if (_selectedItem == null)
            {
                txtLineTotal.Text = "";
                return;
            }
            float total = _selectedItem.Getprice() * (int)nudQty.Value - (float)nudDiscount.Value;
            txtLineTotal.Text = "$" + total.ToString("0.00");
        }

        private void ClearInputs()
        {
            _selectedItem = null;
            gridMenu.ClearSelection();
            txtSelected.Clear();
            txtPrice.Clear();
            txtLineTotal.Clear();
            nudQty.Value = 1;
            nudDiscount.Value = 0;
        }

        private void AddToBill()
        {
            if (_selectedItem == null)
            {
                MessageBox.Show("Please select an item from the menu first.", "No Item Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qty = (int)nudQty.Value;
            float disc = (float)nudDiscount.Value;
            float price = _selectedItem.Getprice();

            BillLine existing = _bill.FirstOrDefault(b => b.Id == _selectedItem.Getid());
            int totalQty = qty + (existing != null ? existing.Qty : 0);
            float totalDisc = disc + (existing != null ? existing.Disc : 0);

            if (totalDisc > price * totalQty)
            {
                MessageBox.Show("Discount cannot be more than the item total.", "Invalid Discount",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
            {
                existing.Qty = totalQty;
                existing.Disc = totalDisc;
            }
            else
            {
                _bill.Add(new BillLine
                {
                    Id = _selectedItem.Getid(),
                    Name = _selectedItem.GetName(),
                    Price = price,
                    Qty = qty,
                    Disc = disc
                });
            }

            RefreshBill();
            ClearInputs();
        }

        private void RefreshBill()
        {
            gridBill.Rows.Clear();
            float subtotal = 0;
            float discount = 0;

            foreach (BillLine line in _bill)
            {
                gridBill.Rows.Add(line.Id, line.Name, line.Price.ToString("0.00"), line.Qty,
                    line.Disc.ToString("0.00"), line.Total.ToString("0.00"));
                subtotal += line.Price * line.Qty;   // before discount
                discount += line.Disc;
            }

            lblSubtotal.Text = "$" + subtotal.ToString("0.00");
            lblDiscount.Text = "$" + discount.ToString("0.00");
            lblGrand.Text = "$" + (subtotal - discount).ToString("0.00");
            stItems.Text = "Items in Bill: " + _bill.Count;
        }

        // =========================================================
        //  HOLD / CANCEL
        // =========================================================
        private void HoldOrder()
        {
            if (_bill.Count == 0)
            {
                MessageBox.Show("The bill is empty. Add at least one item.", "Empty Bill",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                foreach (BillLine line in _bill)
                {
                    _orderService.SaveOrderLine(_invoiceNo, line.Name, line.Qty, line.Total);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the order:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                stStatus.Text = "Status: Save failed";
                return;
            }

            MessageBox.Show("Order #" + _invoiceNo + " saved.\nGrand Total: " + lblGrand.Text, "Order Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            NewOrder();
        }

        private void CancelOrder()
        {
            if (_bill.Count > 0)
            {
                DialogResult r = MessageBox.Show("Cancel this order and clear the bill?", "Cancel Order",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;
            }
            NewOrder();
        }

        private void NewOrder()
        {
            _bill.Clear();
            try
            {
                _invoiceNo = _orderService.GetNextOrderId();
                stStatus.Text = "Status: Ready";
            }
            catch (Exception ex)
            {
                _invoiceNo = 1;
                stStatus.Text = "Status: Database error";
                MessageBox.Show("Could not read orders from database:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtInvoice.Text = _invoiceNo.ToString();
            txtTable.Clear();
            dtpDate.Value = DateTime.Now;
            ClearInputs();
            RefreshBill();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
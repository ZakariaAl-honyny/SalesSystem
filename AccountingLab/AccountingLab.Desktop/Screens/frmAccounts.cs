using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;
using AccountingLab.Business.Interfaces;
using AccountingLab.Business.Requests;
using AccountingLab.Desktop.Helpers;
using AccountingLab.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace AccountingLab.Desktop.Screens;

public partial class frmAccounts : Form
{
    private readonly IServiceProvider _serviceProvider;

    // الحسابات غير الفرعية المعروضة في قائمة «الحساب الأب» — الفهرس فيها = فهرس الكومبو - 1.
    private readonly List<AccountDto> _parentAccounts = new();

    private AccountDto? _selectedAccount;
    private int? _selectedId;
    private bool _isAdding;
    private bool _loading;

    private IAccountService AccountService => _serviceProvider.GetRequiredService<IAccountService>();

    public frmAccounts(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;

        InitializeComponent();
        UiHelper.ApplyForm(this);

        UiHelper.StylePrimaryButton(btnSave);
        UiHelper.StyleSecondaryButton(btnRefresh);
        UiHelper.StyleSecondaryButton(btnNew);
        UiHelper.StyleDangerButton(btnDeactivate);
        UiHelper.StyleSecondaryButton(btnActivate);

        ResetEditor("شجرة الحسابات");
    }

    private async void frmAccounts_Load(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            await LoadTreeAsync(null);
        }
        catch (Exception)
        {
            MessageBox.Show("تعذر تحميل شجرة الحسابات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ============================ تحميل الشجرة ============================

    /// <summary>يحمّل الشجرة ويُعيد true عند النجاح — ليعرف المنادي هل يعرض رسالة النجاح.</summary>
    private async Task<bool> LoadTreeAsync(int? selectId)
    {
        _loading = true;
        try
        {
            var result = await AccountService.GetAllAsync(chkShowInactive.Checked);
            if (!result.IsSuccess || result.Value is null)
            {
                MessageBox.Show(result.Error ?? "تعذر تحميل شجرة الحسابات", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var accounts = result.Value;

            LoadParentCombo(accounts);

            var node = BuildTree(accounts, selectId);
            if (node is not null && node.Tag is AccountDto account)
                ShowAccount(account);
            else
                ResetEditor("شجرة الحسابات");

            return true;
        }
        finally
        {
            _loading = false;
        }
    }

    private void LoadParentCombo(IReadOnlyList<AccountDto> accounts)
    {
        _parentAccounts.Clear();
        _parentAccounts.AddRange(OrderByCode(accounts.Where(a => !a.IsLeaf)));

        cmbParent.BeginUpdate();
        try
        {
            cmbParent.Items.Clear();
            cmbParent.Items.Add("— بدون أب (حساب رئيسي) —");
            foreach (var account in _parentAccounts)
                cmbParent.Items.Add(account.DisplayName);

            cmbParent.SelectedIndex = 0;
        }
        finally
        {
            cmbParent.EndUpdate();
        }
    }

    private TreeNode? BuildTree(IReadOnlyList<AccountDto> accounts, int? selectId)
    {
        var lookup = accounts.ToLookup(a => a.ParentId);
        TreeNode? selected = null;

        tvAccounts.BeginUpdate();
        try
        {
            tvAccounts.Nodes.Clear();

            foreach (var root in OrderByCode(lookup[(int?)null]))
                tvAccounts.Nodes.Add(BuildNode(root, lookup));

            if (selectId.HasValue)
            {
                selected = FindNode(tvAccounts.Nodes, selectId.Value);
                if (selected is not null)
                {
                    var parent = selected.Parent;
                    while (parent is not null)
                    {
                        parent.Expand();
                        parent = parent.Parent;
                    }

                    tvAccounts.SelectedNode = selected;
                }
            }
            else
            {
                tvAccounts.ExpandAll();
            }
        }
        finally
        {
            tvAccounts.EndUpdate();
        }

        return selected;
    }

    private TreeNode BuildNode(AccountDto account, ILookup<int?, AccountDto> lookup)
    {
        var text = account.DisplayName;
        if (!account.IsActive)
            text += " (معطّل)";
        if (!account.IsLeaf)
            text += " [رئيسي]";

        var node = new TreeNode(text)
        {
            Tag = account,
            ToolTipText = string.IsNullOrWhiteSpace(account.Description) ? account.DisplayName : account.Description
        };

        foreach (var child in OrderByCode(lookup[account.Id]))
            node.Nodes.Add(BuildNode(child, lookup));

        return node;
    }

    private static IEnumerable<AccountDto> OrderByCode(IEnumerable<AccountDto> accounts)
        => accounts.OrderBy(a => a.AccountCode, StringComparer.Ordinal);

    private static TreeNode? FindNode(TreeNodeCollection nodes, int id)
    {
        foreach (TreeNode node in nodes)
        {
            if (node.Tag is AccountDto account && account.Id == id)
                return node;

            var found = FindNode(node.Nodes, id);
            if (found is not null)
                return found;
        }

        return null;
    }

    // ============================ المحرر ============================

    private void tvAccounts_AfterSelect(object? sender, TreeViewEventArgs e)
    {
        if (_loading)
            return;

        if (e.Node?.Tag is AccountDto account)
            ShowAccount(account);
    }

    private void ShowAccount(AccountDto account)
    {
        _isAdding = false;
        _selectedId = account.Id;
        _selectedAccount = account;

        txtCode.Text = account.AccountCode;
        txtCode.Enabled = false;

        txtName.Text = account.NameAr;
        txtName.Enabled = true;

        cmbNature.SelectedIndex = (int)account.Nature - 1;
        cmbNature.Enabled = false;

        cmbParent.SelectedIndex = ParentIndexFor(account.ParentId);
        cmbParent.Enabled = false;

        chkIsLeaf.Checked = account.IsLeaf;
        chkIsLeaf.Enabled = true;

        txtDescription.Text = account.Description ?? string.Empty;

        lblMode.Text = "تعديل الحساب: " + account.DisplayName;
        lblSelectedInfo.Text =
            $"الكود: {account.AccountCode} · المستوى: {account.Level} · {(account.IsActive ? "نشط" : "معطّل")}";

        btnSave.Enabled = true;
        btnDeactivate.Enabled = account.IsActive;
        btnActivate.Enabled = !account.IsActive;
    }

    private void ResetEditor(string modeText)
    {
        _isAdding = false;
        _selectedId = null;
        _selectedAccount = null;

        txtCode.Text = string.Empty;
        txtCode.Enabled = false;

        txtName.Text = string.Empty;
        txtName.Enabled = false;

        cmbNature.SelectedIndex = -1;
        cmbNature.Enabled = false;

        if (cmbParent.Items.Count > 0)
            cmbParent.SelectedIndex = 0;
        cmbParent.Enabled = false;

        chkIsLeaf.Checked = false;
        chkIsLeaf.Enabled = false;

        txtDescription.Text = string.Empty;

        lblMode.Text = modeText;
        lblSelectedInfo.Text = "اختر حساباً من الشجرة لعرضه وتعديله، أو اضغط «جديد» لإضافة حساب.";

        btnSave.Enabled = false;
        btnDeactivate.Enabled = false;
        btnActivate.Enabled = false;
    }

    private int ParentIndexFor(int? parentId)
    {
        if (!parentId.HasValue)
            return 0;

        var index = _parentAccounts.FindIndex(a => a.Id == parentId.Value);
        return index < 0 ? 0 : index + 1;
    }

    // ============================ الأزرار ============================

    private void btnNew_Click(object? sender, EventArgs e)
    {
        var previous = _selectedAccount;

        _isAdding = true;
        _selectedId = null;
        _selectedAccount = null;

        txtCode.Text = string.Empty;
        txtCode.Enabled = true;

        txtName.Text = string.Empty;
        txtName.Enabled = true;

        cmbNature.Enabled = true;
        cmbNature.SelectedIndex = previous is null ? 0 : (int)previous.Nature - 1;

        cmbParent.Enabled = true;
        cmbParent.SelectedIndex = previous is not null && !previous.IsLeaf ? ParentIndexFor(previous.Id) : 0;

        chkIsLeaf.Checked = true;
        chkIsLeaf.Enabled = true;

        txtDescription.Text = string.Empty;

        lblMode.Text = "إضافة حساب جديد";
        lblSelectedInfo.Text =
            previous is not null && !previous.IsLeaf
                ? "سيُضاف الحساب الجديد تحت الحساب: " + previous.DisplayName
                : "سيُضاف الحساب الجديد كحساب رئيسي بلا أب.";

        btnSave.Enabled = true;
        btnDeactivate.Enabled = false;
        btnActivate.Enabled = false;

        txtCode.Focus();
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            var code = txtCode.Text.Trim();
            var name = txtName.Text.Trim();

            if (_isAdding && code.Length == 0)
            {
                MessageBox.Show("كود الحساب مطلوب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return;
            }

            if (name.Length == 0)
            {
                MessageBox.Show("اسم الحساب مطلوب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (_isAdding && cmbNature.SelectedIndex < 0)
            {
                MessageBox.Show("طبيعة الحساب مطلوبة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbNature.Focus();
                return;
            }

            if (!_isAdding && !_selectedId.HasValue)
            {
                MessageBox.Show("اختر حساباً من الشجرة أولاً، أو اضغط «جديد» لإضافة حساب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor = Cursors.WaitCursor;
            btnSave.Enabled = false;

            Result<AccountDto> result;

            if (_isAdding)
            {
                var request = new CreateAccountRequest
                {
                    AccountCode = code,
                    NameAr = name,
                    Nature = (AccountNature)(cmbNature.SelectedIndex + 1),
                    ParentId = cmbParent.SelectedIndex <= 0 ? null : _parentAccounts[cmbParent.SelectedIndex - 1].Id,
                    IsLeaf = chkIsLeaf.Checked,
                    Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim()
                };

                result = await AccountService.CreateAsync(request);
            }
            else
            {
                var request = new UpdateAccountRequest
                {
                    NameAr = name,
                    IsLeaf = chkIsLeaf.Checked,
                    Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim()
                };

                result = await AccountService.UpdateAsync(_selectedId!.Value, request);
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(result.Error ?? "تعذر حفظ الحساب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isAdding = false;

            // لا نُظهر رسالة النجاح إلا إذا نجح تحميل الشجرة بعد الحفظ.
            if (await LoadTreeAsync(result.Value?.Id))
                MessageBox.Show("تم حفظ الحساب", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception)
        {
            MessageBox.Show("تعذر حفظ الحساب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            btnSave.Enabled = _isAdding || _selectedId.HasValue;
        }
    }

    private async void btnDeactivate_Click(object? sender, EventArgs e)
        => await ChangeActiveAsync(activate: false);

    private async void btnActivate_Click(object? sender, EventArgs e)
        => await ChangeActiveAsync(activate: true);

    private async Task ChangeActiveAsync(bool activate)
    {
        var account = _selectedAccount;
        if (account is null)
        {
            MessageBox.Show("اختر حساباً من الشجرة أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var question = activate
            ? "هل تريد تنشيط الحساب: " + account.DisplayName + "؟"
            : "هل تريد تعطيل الحساب: " + account.DisplayName + "؟";

        if (MessageBox.Show(question, "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            Cursor = Cursors.WaitCursor;

            Result result = activate
                ? await AccountService.ActivateAsync(account.Id)
                : await AccountService.DeactivateAsync(account.Id);

            if (!result.IsSuccess)
            {
                MessageBox.Show(result.Error ?? "تعذر تنفيذ العملية", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // لا نُظهر رسالة النجاح إلا إذا نجح تحميل الشجرة بعد العملية.
            if (await LoadTreeAsync(account.Id))
                MessageBox.Show(activate ? "تم تنشيط الحساب" : "تم تعطيل الحساب", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception)
        {
            MessageBox.Show("تعذر تنفيذ العملية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
        => await ReloadAsync();

    private async void chkShowInactive_CheckedChanged(object? sender, EventArgs e)
        => await ReloadAsync();

    private async Task ReloadAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            await LoadTreeAsync(_selectedId);
        }
        catch (Exception)
        {
            MessageBox.Show("تعذر تحميل شجرة الحسابات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}

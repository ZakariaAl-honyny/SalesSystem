using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;
using AccountingLab.Business.Interfaces;
using AccountingLab.Business.Requests;
using AccountingLab.Desktop.Helpers;
using AccountingLab.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace AccountingLab.Desktop.Screens;

/// <summary>
/// شاشة القيود اليومية: قائمة القيود مع تصفية فورية، ومحرر القيد (مسودة ← ترحيل ← إلغاء بقيد عكسي).
/// </summary>
public partial class frmJournalEntries : Form
{
    private enum EditorState
    {
        Empty,
        New,
        Draft,
        Posted,
        Cancelled
    }

    private static readonly Color BalancedColor = Color.FromArgb(14, 110, 90);
    private static readonly Color UnbalancedColor = Color.FromArgb(192, 0, 0);
    private static readonly Color DraftColor = Color.FromArgb(180, 120, 0);
    private static readonly Color NeutralColor = Color.FromArgb(60, 60, 60);

    private readonly IServiceProvider _serviceProvider;

    private List<AccountDto> _accounts = new();
    private JournalEntryDto? _currentEntry;
    private EditorState _state = EditorState.Empty;

    private bool _suppressSelection;
    private bool _suppressTotals;
    private bool _suppressFilter;

    private IJournalEntryService JournalEntryService => _serviceProvider.GetRequiredService<IJournalEntryService>();
    private IAccountService AccountService => _serviceProvider.GetRequiredService<IAccountService>();

    public frmJournalEntries(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        // عمود الحساب (ComboBox) قد لا يحلّ قيمته لحظياً — لا نريد استثناءات DataGridView تصل للمستخدم.
        dgvLines.DataError += (s, e) => e.ThrowException = false;
    }

    #region تحميل الشاشة والبيانات

    private async void frmJournalEntries_Load(object? sender, EventArgs e)
    {
        UiHelper.ApplyForm(this);
        UiHelper.StyleGrid(dgvEntries);
        UiHelper.StyleGrid(dgvLines);

        // شبكة السطور شبكة إدخال: نحتاج رأس الصف لتحديد السطر وحذفه.
        dgvLines.RowHeadersVisible = true;

        UiHelper.StyleSecondaryButton(btnRefresh);
        UiHelper.StyleSecondaryButton(btnRefreshList);
        UiHelper.StylePrimaryButton(btnSave);
        UiHelper.StylePrimaryButton(btnPost);
        UiHelper.StyleDangerButton(btnCancel);
        UiHelper.StyleDangerButton(btnDelete);

        _suppressFilter = true;
        try
        {
            var today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = today;
            dtpEntryDate.Value = today;
        }
        finally
        {
            _suppressFilter = false;
        }

        ResetEditor();

        Cursor = Cursors.WaitCursor;
        try
        {
            await LoadAccountsAsync();
            await LoadEntriesAsync();
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر تحميل البيانات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async Task LoadAccountsAsync()
    {
        var result = await AccountService.GetAllAsync(includeInactive: true);

        if (!result.IsSuccess || result.Value == null)
        {
            MessageBox.Show(this, result.Error ?? "تعذر تحميل دليل الحسابات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // الترحيل على الحسابات الفرعية فقط (الحسابات الرئيسية لا تُرحَّل عليها).
        _accounts = result.Value.Where(a => a.IsLeaf).ToList();

        colAccount.DataSource = null;
        colAccount.DataSource = _accounts;
    }

    private async Task LoadEntriesAsync(int? selectId = null)
    {
        var search = txtSearch.Text.Trim();
        var status = cmbStatus.SelectedIndex switch
        {
            1 => JournalEntryStatus.Draft,
            2 => JournalEntryStatus.Posted,
            3 => JournalEntryStatus.Cancelled,
            _ => (JournalEntryStatus?)null
        };

        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await JournalEntryService.GetAllAsync(
                search.Length == 0 ? null : search,
                status,
                dtpFrom.Value.Date,
                dtpTo.Value.Date);

            if (!result.IsSuccess)
            {
                MessageBox.Show(this, result.Error ?? "تعذر تحميل القيود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _suppressSelection = true;
            try
            {
                dgvEntries.Rows.Clear();

                if (result.Value != null)
                {
                    foreach (var item in result.Value)
                    {
                        var rowIndex = dgvEntries.Rows.Add(
                            item.EntryNumber,
                            FormatDate(item.EntryDate),
                            item.Description,
                            TypeText(item.EntryType),
                            StatusText(item.Status),
                            FormatAmount(item.TotalDebit),
                            FormatAmount(item.TotalCredit));

                        dgvEntries.Rows[rowIndex].Tag = item.Id;
                    }
                }

                dgvEntries.ClearSelection();
            }
            finally
            {
                _suppressSelection = false;
            }

            if (selectId.HasValue)
                SelectEntryRow(selectId.Value);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر تحميل القيود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void SelectEntryRow(int entryId)
    {
        _suppressSelection = true;
        try
        {
            dgvEntries.ClearSelection();

            foreach (DataGridViewRow row in dgvEntries.Rows)
            {
                if (row.Tag is int rowId && rowId == entryId)
                {
                    row.Selected = true;
                    dgvEntries.CurrentCell = row.Cells[colEntryNumber.Name];
                    break;
                }
            }
        }
        finally
        {
            _suppressSelection = false;
        }
    }

    private async Task LoadEntryAsync(int entryId)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await JournalEntryService.GetByIdAsync(entryId);

            if (!result.IsSuccess || result.Value == null)
            {
                MessageBox.Show(this, result.Error ?? "تعذر تحميل القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ApplyEntry(result.Value);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر تحميل القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    #endregion

    #region المحرر: تحميل القيد / قيد جديد / حالة التحرير

    private void ApplyEntry(JournalEntryDto entry)
    {
        _currentEntry = entry;

        txtEntryNumber.Text = string.IsNullOrWhiteSpace(entry.EntryNumber) ? "(تلقائي)" : entry.EntryNumber;
        dtpEntryDate.Value = entry.EntryDate == default ? DateTime.Today : entry.EntryDate.Date;
        txtDescription.Text = entry.Description;
        cmbEntryType.SelectedIndex = entry.EntryType == JournalEntryType.Opening ? 1 : 0;
        lblStatus.Text = StatusText(entry.Status);
        lblStatus.ForeColor = StatusColor(entry.Status);

        ApplyState(entry.Status switch
        {
            JournalEntryStatus.Posted => EditorState.Posted,
            JournalEntryStatus.Cancelled => EditorState.Cancelled,
            _ => EditorState.Draft
        });

        _suppressTotals = true;
        try
        {
            dgvLines.Rows.Clear();

            foreach (var line in entry.Lines)
            {
                var values = new object[]
                {
                    line.AccountId,
                    line.Description ?? string.Empty,
                    line.Debit == 0m ? string.Empty : line.Debit.ToString("0.00", CultureInfo.InvariantCulture),
                    line.Credit == 0m ? string.Empty : line.Credit.ToString("0.00", CultureInfo.InvariantCulture)
                };

                dgvLines.Rows.Add(values);
            }

            dgvLines.ClearSelection();
        }
        finally
        {
            _suppressTotals = false;
        }

        RecalculateTotals();
    }

    private void StartNewEntry()
    {
        _currentEntry = null;

        txtEntryNumber.Text = "(تلقائي)";
        dtpEntryDate.Value = DateTime.Today;
        txtDescription.Text = string.Empty;
        cmbEntryType.SelectedIndex = 0;
        lblStatus.Text = "جديد (لم يُحفظ)";
        lblStatus.ForeColor = NeutralColor;

        ApplyState(EditorState.New);

        _suppressTotals = true;
        try
        {
            // إنهاء أي تحرير جارٍ أولاً حتى لا يرفض DataGridView مسح الصفوف وصف الإدخال يحتوي بيانات.
            dgvLines.EndEdit();
            dgvLines.Rows.Clear();

            // مع AllowUserToAddRows يُبقي DataGridView صف الإدخال الجديد؛ نضيف صفاً عادياً (غير IsNewRow)
            // ليكون هناك دائماً صف تحرير حقيقي يُقرأ ويُحفظ.
            dgvLines.Rows.Add();
        }
        finally
        {
            _suppressTotals = false;
        }

        RecalculateTotals();

        _suppressSelection = true;
        try
        {
            dgvEntries.CurrentCell = null;
            dgvEntries.ClearSelection();
        }
        finally
        {
            _suppressSelection = false;
        }

        txtDescription.Focus();
    }

    private void ResetEditor()
    {
        _currentEntry = null;

        txtEntryNumber.Text = "(تلقائي)";
        dtpEntryDate.Value = DateTime.Today;
        txtDescription.Text = string.Empty;
        cmbEntryType.SelectedIndex = 0;
        lblStatus.Text = "—";
        lblStatus.ForeColor = NeutralColor;

        ApplyState(EditorState.Empty);

        _suppressTotals = true;
        try
        {
            dgvLines.Rows.Clear();
        }
        finally
        {
            _suppressTotals = false;
        }

        RecalculateTotals();

        _suppressSelection = true;
        try
        {
            dgvEntries.CurrentCell = null;
            dgvEntries.ClearSelection();
        }
        finally
        {
            _suppressSelection = false;
        }
    }

    /// <summary>تفعيل/تعطيل الحقول والشبكة والأزرار حسب حالة القيد.</summary>
    private void ApplyState(EditorState state)
    {
        _state = state;

        var editable = state == EditorState.New || state == EditorState.Draft;

        dtpEntryDate.Enabled = editable;
        txtDescription.ReadOnly = !editable;
        txtDescription.BackColor = editable ? SystemColors.Window : SystemColors.Control;
        cmbEntryType.Enabled = editable;

        // الترتيب مقصود: لا نجعل الإضافة/الحذف مفعّلة على شبكة للقراءة ولا العكس.
        if (editable)
        {
            dgvLines.ReadOnly = false;
            dgvLines.AllowUserToDeleteRows = true;
            SetAllowAddRows(true);
        }
        else
        {
            dgvLines.AllowUserToDeleteRows = false;
            SetAllowAddRows(false);
            dgvLines.ReadOnly = true;
        }

        btnNew.Enabled = true;
        btnRefreshList.Enabled = true;
        btnSave.Enabled = editable;
        btnPost.Enabled = state == EditorState.Draft;
        btnDelete.Enabled = state == EditorState.Draft;
        btnCancel.Enabled = state == EditorState.Posted;
    }

    /// <summary>
    /// تشغيل/إيقاف صف الإدخال الجديد بأمان — DataGridView يرفض الإيقاف لو كان الصف الجديد يحتوي بيانات.
    /// </summary>
    private void SetAllowAddRows(bool allow)
    {
        if (dgvLines.AllowUserToAddRows == allow)
            return;

        if (allow)
        {
            dgvLines.AllowUserToAddRows = true;
            return;
        }

        try
        {
            dgvLines.EndEdit();
            dgvLines.AllowUserToAddRows = false;
        }
        catch (InvalidOperationException)
        {
            if (dgvLines.Rows.Count > 0 && dgvLines.Rows[dgvLines.Rows.Count - 1].IsNewRow)
                dgvLines.Rows.RemoveAt(dgvLines.Rows.Count - 1);

            dgvLines.AllowUserToAddRows = false;
        }
    }

    #endregion

    #region المجاميع

    private void RecalculateTotals()
    {
        if (_suppressTotals)
            return;

        decimal debit = 0m;
        decimal credit = 0m;

        foreach (DataGridViewRow row in dgvLines.Rows)
        {
            // نتجاهل صف الإدخال الجديد ما دام فارغاً.
            if (row.IsNewRow && IsRowEmpty(row))
                continue;

            debit += ParseAmountOrZero(CellText(row, colDebit.Name));
            credit += ParseAmountOrZero(CellText(row, colCredit.Name));
        }

        lblTotalDebit.Text = $"إجمالي المدين: {FormatAmount(debit)}";
        lblTotalCredit.Text = $"إجمالي الدائن: {FormatAmount(credit)}";

        if (debit == 0m && credit == 0m)
        {
            lblBalance.Text = "الحالة: —";
            lblBalance.ForeColor = NeutralColor;
        }
        else if (Math.Abs(debit - credit) < 0.005m)
        {
            lblBalance.Text = "الحالة: متوازن ✓";
            lblBalance.ForeColor = BalancedColor;
        }
        else
        {
            lblBalance.Text = "الحالة: غير متوازن ✗";
            lblBalance.ForeColor = UnbalancedColor;
        }
    }

    private void dgvLines_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        RecalculateTotals();
    }

    private void dgvLines_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        RecalculateTotals();
    }

    private void dgvLines_RowsRemoved(object? sender, DataGridViewRowsRemovedEventArgs e)
    {
        RecalculateTotals();
    }

    private void dgvLines_UserDeletedRow(object? sender, DataGridViewRowEventArgs e)
    {
        RecalculateTotals();
    }

    private void dgvLines_UserAddedRow(object? sender, DataGridViewRowEventArgs e)
    {
        RecalculateTotals();
    }

    #endregion

    #region أوامر القيد

    private async Task SaveAsync()
    {
        if (_state != EditorState.New && _state != EditorState.Draft)
            return;

        var description = txtDescription.Text.Trim();
        if (description.Length == 0)
        {
            MessageBox.Show(this, "وصف القيد مطلوب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDescription.Focus();
            return;
        }

        var lines = new List<JournalEntryLineRequest>();
        try
        {
            dgvLines.EndEdit();

            if (!TryBuildLineRequests(out lines))
                return;
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر قراءة سطور القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var entryDate = dtpEntryDate.Value.Date;
        var entryType = cmbEntryType.SelectedIndex == 1 ? JournalEntryType.Opening : JournalEntryType.Manual;

        Cursor = Cursors.WaitCursor;
        btnSave.Enabled = false;
        try
        {
            Result<JournalEntryDto> result;

            if (_currentEntry == null)
            {
                var request = new CreateJournalEntryRequest
                {
                    EntryDate = entryDate,
                    Description = description,
                    EntryType = entryType,
                    Lines = lines
                };

                result = await JournalEntryService.CreateAsync(request);
            }
            else
            {
                var request = new UpdateJournalEntryRequest
                {
                    EntryDate = entryDate,
                    Description = description,
                    EntryType = entryType,
                    Lines = lines
                };

                result = await JournalEntryService.UpdateAsync(_currentEntry.Id, request);
            }

            if (!result.IsSuccess || result.Value == null)
            {
                MessageBox.Show(this, result.Error ?? "تعذر حفظ القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ApplyState(_state);
                return;
            }

            var saved = result.Value;

            EnsureDateInFilter(saved.EntryDate);
            await LoadEntriesAsync(saved.Id);
            ApplyEntry(saved);

            MessageBox.Show(this, "تم حفظ القيد", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر حفظ القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ApplyState(_state);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async Task PostCurrentAsync()
    {
        if (_currentEntry == null)
        {
            MessageBox.Show(this, "احفظ القيد أولاً ثم رحّله", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            this,
            "هل تريد ترحيل القيد؟ لا يمكن تعديله بعد الترحيل.",
            "تأكيد",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await JournalEntryService.PostAsync(_currentEntry.Id);

            if (!result.IsSuccess || result.Value == null)
            {
                MessageBox.Show(this, result.Error ?? "تعذر ترحيل القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var posted = result.Value;

            EnsureDateInFilter(posted.EntryDate);
            await LoadEntriesAsync(posted.Id);
            ApplyEntry(posted);

            MessageBox.Show(this, "تم ترحيل القيد", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر ترحيل القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async Task CancelCurrentAsync()
    {
        if (_currentEntry == null)
        {
            MessageBox.Show(this, "اختر قيداً مرحّلاً لإلغائه", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            this,
            "هل تريد إلغاء القيد؟ سيُنشأ قيد عكسي تلقائياً.",
            "تأكيد",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await JournalEntryService.CancelAsync(_currentEntry.Id);

            if (!result.IsSuccess || result.Value == null)
            {
                MessageBox.Show(this, result.Error ?? "تعذر إلغاء القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var cancelled = result.Value;

            EnsureDateInFilter(cancelled.EntryDate);
            await LoadEntriesAsync(cancelled.Id);
            ApplyEntry(cancelled);

            MessageBox.Show(this, "تم إلغاء القيد وإنشاء قيد عكسي", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر إلغاء القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async Task DeleteDraftAsync()
    {
        if (_currentEntry == null)
        {
            MessageBox.Show(this, "اختر قيداً مسودة لحذفه", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            this,
            "هل تريد حذف القيد المسودة؟ لا يمكن الرجوع عن الحذف.",
            "تأكيد",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
            return;

        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await JournalEntryService.DeleteDraftAsync(_currentEntry.Id);

            if (!result.IsSuccess)
            {
                MessageBox.Show(this, result.Error ?? "تعذر حذف القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ResetEditor();
            await LoadEntriesAsync();

            MessageBox.Show(this, "تم حذف القيد المسودة", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر حذف القيد", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    #endregion

    #region بناء الأسطر من الشبكة

    private bool TryBuildLineRequests(out List<JournalEntryLineRequest> lines)
    {
        lines = new List<JournalEntryLineRequest>();
        var lineNumber = 0;

        foreach (DataGridViewRow row in dgvLines.Rows)
        {
            // صف الإدخال الجديد يُتخطّى فقط ما دام فارغاً؛ إن كُتب فيه سطر فيُقرأ ويُحفظ كأي صف عادي.
            if (row.IsNewRow && IsRowEmpty(row))
                continue;

            var accountValue = row.Cells[colAccount.Name].Value;
            var lineDescription = CellText(row, colLineDescription.Name);
            var debitText = CellText(row, colDebit.Name);
            var creditText = CellText(row, colCredit.Name);

            // تخطَّ الصف الفارغ تماماً.
            if (IsEmptyAccount(accountValue) && lineDescription.Length == 0 && debitText.Length == 0 && creditText.Length == 0)
                continue;

            lineNumber++;

            if (IsEmptyAccount(accountValue))
            {
                MessageBox.Show(this, $"اختر الحساب في السطر رقم {lineNumber}", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvLines.CurrentCell = row.Cells[colAccount.Name];
                return false;
            }

            if (!TryParseAmount(debitText, out var debit))
            {
                MessageBox.Show(this, $"مبلغ غير صالح في السطر رقم {lineNumber}", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvLines.CurrentCell = row.Cells[colDebit.Name];
                return false;
            }

            if (!TryParseAmount(creditText, out var credit))
            {
                MessageBox.Show(this, $"مبلغ غير صالح في السطر رقم {lineNumber}", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvLines.CurrentCell = row.Cells[colCredit.Name];
                return false;
            }

            lines.Add(new JournalEntryLineRequest
            {
                AccountId = Convert.ToInt32(accountValue, CultureInfo.InvariantCulture),
                Debit = debit,
                Credit = credit,
                Description = lineDescription.Length == 0 ? null : lineDescription
            });
        }

        if (lines.Count == 0)
        {
            MessageBox.Show(this, "أضف سطراً واحداً على الأقل للقيد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    #endregion

    #region أحداث الواجهة

    private async void dgvEntries_SelectionChanged(object? sender, EventArgs e)
    {
        if (_suppressSelection)
            return;

        if (dgvEntries.CurrentRow?.Tag is not int entryId)
            return;

        if (_currentEntry != null && _currentEntry.Id == entryId)
            return;

        await LoadEntryAsync(entryId);
    }

    private async void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (_suppressFilter)
            return;

        await LoadEntriesAsync();
    }

    private async void cmbStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressFilter)
            return;

        await LoadEntriesAsync();
    }

    private async void dtpFrom_ValueChanged(object? sender, EventArgs e)
    {
        if (_suppressFilter)
            return;

        await LoadEntriesAsync();
    }

    private async void dtpTo_ValueChanged(object? sender, EventArgs e)
    {
        if (_suppressFilter)
            return;

        await LoadEntriesAsync();
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadEntriesAsync(_currentEntry?.Id);
    }

    private async void btnRefreshList_Click(object? sender, EventArgs e)
    {
        await LoadEntriesAsync(_currentEntry?.Id);
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        StartNewEntry();
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        await SaveAsync();
    }

    private async void btnPost_Click(object? sender, EventArgs e)
    {
        await PostCurrentAsync();
    }

    private async void btnCancel_Click(object? sender, EventArgs e)
    {
        await CancelCurrentAsync();
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        await DeleteDraftAsync();
    }

    private async void frmJournalEntries_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F2)
        {
            e.Handled = true;
            StartNewEntry();
        }
        else if (e.KeyCode == Keys.F4)
        {
            e.Handled = true;
            await PostCurrentAsync();
        }
        else if (e.KeyCode == Keys.F5)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            await LoadEntriesAsync(_currentEntry?.Id);
        }
    }

    #endregion

    #region أدوات مساعدة

    /// <summary>
    /// يوسّع مدى التصفية ليشمل تاريخ القيد بعد الحفظ/الترحيل/الإلغاء كي لا يختفي القيد من القائمة.
    /// </summary>
    private void EnsureDateInFilter(DateTime entryDate)
    {
        var date = entryDate.Date;

        if (date >= dtpFrom.Value.Date && date <= dtpTo.Value.Date)
            return;

        _suppressFilter = true;
        try
        {
            if (date < dtpFrom.Value.Date)
                dtpFrom.Value = date;
            if (date > dtpTo.Value.Date)
                dtpTo.Value = date;
        }
        finally
        {
            _suppressFilter = false;
        }
    }

    private static string CellText(DataGridViewRow row, string columnName)
        => (row.Cells[columnName].Value?.ToString() ?? string.Empty).Trim();

    private static bool IsEmptyAccount(object? accountValue)
        => accountValue == null || accountValue == DBNull.Value || accountValue.ToString()!.Trim().Length == 0;

    private static bool IsRowEmpty(DataGridViewRow row)
    {
        foreach (DataGridViewCell cell in row.Cells)
        {
            if (cell.Value == null || cell.Value == DBNull.Value)
                continue;

            if (cell.Value.ToString()!.Trim().Length > 0)
                return false;
        }

        return true;
    }

    /// <summary>فراغ ⇒ صفر؛ فشل التحويل أو قيمة سالبة ⇒ false.</summary>
    private static bool TryParseAmount(string text, out decimal amount)
    {
        amount = 0m;

        var value = text.Trim();
        if (value.Length == 0)
            return true;

        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
            return false;

        if (parsed < 0m)
            return false;

        amount = parsed;
        return true;
    }

    private static decimal ParseAmountOrZero(string text)
        => TryParseAmount(text, out var amount) ? amount : 0m;

    private static string FormatAmount(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);

    private static string FormatDate(DateTime value) => value.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

    private static string StatusText(JournalEntryStatus status) => status switch
    {
        JournalEntryStatus.Draft => "مسودة",
        JournalEntryStatus.Posted => "مرحّل",
        JournalEntryStatus.Cancelled => "ملغى",
        _ => "—"
    };

    private static string TypeText(JournalEntryType type) => type switch
    {
        JournalEntryType.Manual => "يدوي",
        JournalEntryType.Opening => "افتتاحي",
        _ => "—"
    };

    private static Color StatusColor(JournalEntryStatus status) => status switch
    {
        JournalEntryStatus.Draft => DraftColor,
        JournalEntryStatus.Posted => BalancedColor,
        JournalEntryStatus.Cancelled => UnbalancedColor,
        _ => NeutralColor
    };

    #endregion
}

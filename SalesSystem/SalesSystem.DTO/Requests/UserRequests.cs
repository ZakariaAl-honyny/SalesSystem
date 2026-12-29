namespace SalesSystem.DTO.Requests;

// ─── User CRUD ────────────────────────────────────────
// كلمة المرور أُزيلت من الطلبات (TASK-094 — قرار المالك 2026-12-29):
// الإنشاء يهشّر الافتراضية من البيت الواحد DefaultCredentials.DefaultPassword،
// والتعديل لا يغيّر كلمة المرور إطلاقاً — التغيير من شاشة تغيير كلمة المرور أو إعادة التعيين الإدارية.

public record CreateUserRequest(
    string UserName,
    int? DefaultCashBoxId = null);

public record UpdateUserRequest(
    bool? IsLocked = null,
    bool? IsActive = null,
    int? DefaultCashBoxId = null);

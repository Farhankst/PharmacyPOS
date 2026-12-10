# PharmacyPOS workspace UI standard
Use the shared app.css workspace rules for all new modules. The approved guest login is intentionally isolated.

- Segoe UI, system-ui fallback; page title 22px/700, section heading 18px/600, body 14px/400, subtitle 13px/400.
- Table headers 13px/600, body 14px/400, minimum standard row height 52px; align actions and numeric amounts right. Wrap tables in list-table-card table-responsive and use standard-list-table. Wide tables scroll horizontally on mobile.
- Use list-page-heading with title/subtitle on left and page-actions on right. Put Create inside list page, not separate sidebar menu.
- Use surface-panel standard-form (max width 820px), labels 13px/600, controls 40px/14px, form-actions with primary Save/Create and secondary Cancel. Keep existing EditForm method, FormName, validation and handlers.
- Use surface-panel list-filter and filter-form; list-count and list-pagination for filtered results.
- Buttons 13px/600, height at least 40px; row actions btn-sm at least 32px. Use btn-outline-primary for Edit/Manage and btn-outline-danger for destructive actions.
- Use status-pill status-positive/status-neutral/status-warning with descriptive text. Preserve existing authorization and server validation.
- Navy/teal palette and approved compact login remain unchanged. Dashboard banner has intentional 24px display heading. No new dependency or database migration.

Verify locally: build, view product/user/role lists, all create/edit forms, audit filters, account profile, mobile horizontal scroll, permissions, login and logout. No business logic changes intended.

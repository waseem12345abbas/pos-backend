# POS Pharmacy Refactor - Feature-Based Architecture (Backwards Compatible)

## Plan Steps
- [x] 1. Create/adjust repository split (DashboardRepository, SalesRepository, InventoryRepository, MedicineRepository, ReportsRepository)
- [x] 2. Refactor DashboardRepository to expose smaller methods used by dashboard section endpoints.
- [ ] 3. Optimize EF queries in DashboardRepository, ReportsRepository, MedicineRepository, InventoryRepository (projection, AsNoTracking, no unnecessary Include, SQL-side filtering).
- [ ] 4. Add pagination support for medicines, orders, and report orders list (new endpoints/params alongside existing endpoints).
- [ ] 5. Split Angular services by feature (create dashboard.service.ts, reports.service.ts, keep order.service.ts for cart/orders).
- [ ] 6. Update dashboard page to use independent API calls + separate loading states per section.
- [ ] 7. Prevent unnecessary API calls (only load sections when opened/visible; lazy load where applicable).
- [ ] 8. Add debounce for medicine search (in relevant component).
- [ ] 9. Verify UI behavior: dashboard renders same data shape; `/api/dashboard/stats` remains supported.
- [ ] 10. Build + run smoke tests (backend compile, frontend compile, manual dashboard verification).


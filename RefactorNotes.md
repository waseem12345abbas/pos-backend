# Refactor Notes (performance)

## What caused slow loading
- Dashboard stats and reports are computed in one repo method, often loading more data than needed.
- Frontend blocks rendering on a single combined response.

## What improves after refactor
- Split dashboard into smaller endpoints so the UI can render partial data quickly.
- Move logic into feature repositories to reduce coupling and make queries targeted.
- Use EF query optimizations (`AsNoTracking`, projections, SQL aggregation).

## Constraints respected
- No UI template redesign.
- Existing DTOs preserved unless unavoidable.
- Order creation / stock deduction business logic unchanged.


// ─────────────────────────────────────────
// config.js
// Central configuration — update API_BASE
// to match your running API port or Azure URL
// ─────────────────────────────────────────

const CONFIG = {
  //API_BASE: 'http://localhost:5000/api/employees',
  API_BASE: 'https://employeedirectory-api-chhmbjbacfb2a9dn.southeastasia-01.azurewebsites.net/api/employees',
  DEFAULT_PAGE:  1,
  DEFAULT_SIZE:  5,
  MIN_SEARCH:    3,       // minimum chars before search fires
  SEARCH_DELAY:  400,     // debounce delay in ms
  PAGE_SIZES:    [5, 10, 20],
  DEPARTMENTS:   ['Engineering', 'Product', 'Design', 'HR', 'Marketing', 'Finance', 'Operations'],
};

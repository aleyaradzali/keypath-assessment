// ─────────────────────────────────────────
// api.js
// All API calls in one place.
// Returns data or throws an error — never
// touches the DOM directly.
// ─────────────────────────────────────────

const Api = {

  // GET /api/employees — fetch paginated, sorted, filtered list
  async getEmployees({ page, pageSize, sortBy, sortDesc, search }) {
    const params = new URLSearchParams({ page, pageSize, sortBy, sortDesc });
    if (search && search.length >= CONFIG.MIN_SEARCH) {
      params.append('search', search);
    }
    const res = await fetch(`${CONFIG.API_BASE}?${params}`);
    if (!res.ok) throw new Error(`Failed to fetch employees (${res.status})`);
    return res.json(); // { data, totalCount, totalPages, currentPage, pageSize }
  },

  // POST /api/employees/json — submit as JSON body
  async createViaJson(payload) {
    const res = await fetch(`${CONFIG.API_BASE}/json`, {
      method:  'POST',
      headers: { 'Content-Type': 'application/json' },
      body:    JSON.stringify(payload),
    });
    if (!res.ok) throw new Error(await _extractError(res));
    return res.json();
  },

  // POST /api/employees/form — submit as multipart form-data
  async createViaForm(payload) {
    const fd = new FormData();
    Object.entries(payload).forEach(([k, v]) => fd.append(k, v));
    const res = await fetch(`${CONFIG.API_BASE}/form`, { method: 'POST', body: fd });
    if (!res.ok) throw new Error(await _extractError(res));
    return res.json();
  },

  // POST /api/employees/query — submit as query string
  async createViaQuery(payload) {
    const params = new URLSearchParams(payload);
    const res = await fetch(`${CONFIG.API_BASE}/query?${params}`, { method: 'POST' });
    if (!res.ok) throw new Error(await _extractError(res));
    return res.json();
  },

  // DELETE /api/employees/{id}
  async deleteEmployee(id) {
    const res = await fetch(`${CONFIG.API_BASE}/${id}`, { method: 'DELETE' });
    if (res.status !== 204) throw new Error(`Failed to delete employee (${res.status})`);
  },

};

// ── Private helper — extract readable error from response ──
async function _extractError(res) {
  try {
    const body = await res.json();
    return JSON.stringify(body);
  } catch {
    return `Server error (${res.status})`;
  }
}

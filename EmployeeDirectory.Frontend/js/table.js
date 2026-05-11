// ─────────────────────────────────────────
// table.js
// Handles rendering the employee table
// and column sort headers.
// ─────────────────────────────────────────

const Table = {

  // Render employee rows into <tbody id="tableBody">
  render(employees) {
    const tbody = document.getElementById('tableBody');

    if (!employees.length) {
      tbody.innerHTML = `
        <tr>
          <td colspan="7" class="empty">No employees found matching your search.</td>
        </tr>`;
      return;
    }

    tbody.innerHTML = employees.map(e => `
      <tr>
        <td><strong>${_esc(e.name)}</strong></td>
        <td>${_esc(e.email)}</td>
        <td><span class="badge ${_deptBadge(e.department)}">${_esc(e.department)}</span></td>
        <td>${_esc(e.role)}</td>
        <td>${_formatDate(e.hireDate)}</td>
        <td>${_formatDate(e.createdOn)}</td>
        <td>
          <button class="btn btn-danger"
            onclick="App.deleteEmployee(${e.id}, '${_esc(e.name)}')">
            Delete
          </button>
        </td>
      </tr>
    `).join('');
  },

  // Show loading state
  setLoading() {
    document.getElementById('tableBody').innerHTML = `
      <tr><td colspan="7" class="loading">Loading employees...</td></tr>`;
  },

  // Show connection error state
  setError() {
    document.getElementById('tableBody').innerHTML = `
      <tr>
        <td colspan="7" class="empty">
          Could not connect to API.<br/>
          Check that the API is running and <code>API_BASE</code> in config.js is correct.
        </td>
      </tr>`;
  },

  // Update sort arrow icons on column headers
  updateSortHeaders(currentSort, currentDesc) {
    document.querySelectorAll('thead th[data-col]').forEach(th => {
      const isActive = th.dataset.col === currentSort;
      th.classList.toggle('active', isActive);
      th.querySelector('.sort-icon').textContent =
        isActive ? (currentDesc ? '↓' : '↑') : '↕';
    });
  },

};

// ── Private helpers ──

function _esc(str) {
  return String(str ?? '')
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;');
}

function _formatDate(d) {
  if (!d) return '—';
  return new Date(d).toLocaleDateString('en-MY', {
    year: 'numeric', month: 'short', day: 'numeric'
  });
}

function _deptBadge(dept) {
  const map = {
    'Engineering': 'badge-eng',
    'Product':     'badge-prod',
    'HR':          'badge-hr',
    'Design':      'badge-des',
    'Marketing':   'badge-mkt',
    'Finance':     'badge-fin',
  };
  return map[dept] || 'badge-def';
}

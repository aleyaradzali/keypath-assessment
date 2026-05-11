// ─────────────────────────────────────────
// app.js
// Main controller — manages shared state
// and coordinates all other modules.
// This is the only file that holds state.
// ─────────────────────────────────────────

const App = {

  // ── Shared State ──
  state: {
    page:        CONFIG.DEFAULT_PAGE,
    pageSize:    CONFIG.DEFAULT_SIZE,
    sortBy:      'name',
    sortDesc:    false,
    search:      '',
    totalPages:  1,
    totalCount:  0,
    allTotal:    0,   // total without any search filter
  },

  // ── Init — called when page loads ──
  async init() {
    Form.init();
    Search.init();
    await this._loadEmployees();
  },

  // ── Load employees and update all UI components ──
  async _loadEmployees() {
    Table.setLoading();

    try {
      const result = await Api.getEmployees({
        page:     this.state.page,
        pageSize: this.state.pageSize,
        sortBy:   this.state.sortBy,
        sortDesc: this.state.sortDesc,
        search:   this.state.search,
      });

      // Update state
      this.state.totalPages = result.totalPages;
      this.state.totalCount = result.totalCount;
      if (!this.state.search) this.state.allTotal = result.totalCount;

      // Update all UI components
      Table.render(result.data);
      Table.updateSortHeaders(this.state.sortBy, this.state.sortDesc);
      Pagination.render(result);
      Stats.update(this.state);
      Search.setResultHint(this.state.search, result.totalCount);

    } catch (err) {
      Table.setError();
      console.error('Failed to load employees:', err);
    }
  },

  // ── Called by Search when input changes ──
  onSearchChange(search) {
    this.state.search = search;
    this.state.page   = CONFIG.DEFAULT_PAGE;
    this._loadEmployees();
  },

  // ── Called by column header click ──
  onSort(col) {
    if (this.state.sortBy === col) {
      this.state.sortDesc = !this.state.sortDesc;
    } else {
      this.state.sortBy   = col;
      this.state.sortDesc = false;
    }
    this.state.page = CONFIG.DEFAULT_PAGE;
    this._loadEmployees();
  },

  // ── Called by pagination buttons ──
  goPage(page) {
    if (page < 1 || page > this.state.totalPages) return;
    this.state.page = page;
    this._loadEmployees();
  },

  // ── Called by page size dropdown ──
  onPageSizeChange() {
    this.state.pageSize = Number(document.getElementById('pageSizeSelect').value);
    this.state.page     = CONFIG.DEFAULT_PAGE;
    this._loadEmployees();
  },

  // ── Called by delete button in table row ──
  async deleteEmployee(id, name) {
    if (!confirm(`Delete "${name}"? This cannot be undone.`)) return;
    try {
      await Api.deleteEmployee(id);
      Alert.show('alertBox', `"${name}" deleted successfully.`, 'success');
      this._loadEmployees();
    } catch (err) {
      Alert.show('alertBox', err.message, 'error');
    }
  },

  // ── Called by form after successful add ──
  refresh() {
    this.state.search = '';
    this.state.page   = CONFIG.DEFAULT_PAGE;
    document.getElementById('searchInput').value = '';
    this._loadEmployees();
  },

};

// ─────────────────────────────────────────
// Stats — updates the 3 stat cards at top
// ─────────────────────────────────────────
const Stats = {
  update({ allTotal, totalCount, page, totalPages }) {
    document.getElementById('statTotal').textContent    = allTotal || totalCount;
    document.getElementById('statFiltered').textContent = totalCount;
    document.getElementById('statPage').textContent     = `${page} / ${totalPages || 1}`;
  },
};

// ── Bootstrap the app when DOM is ready ──
document.addEventListener('DOMContentLoaded', () => App.init());

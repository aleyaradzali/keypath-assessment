// ─────────────────────────────────────────
// search.js
// Handles search input behaviour:
// - minimum 3 characters before firing
// - debounce to avoid too many API calls
// - hint text feedback to the user
// ─────────────────────────────────────────

const Search = {

  _timer: null,

  // Call this once on page load to attach the input listener
  init() {
    const input = document.getElementById('searchInput');
    input.addEventListener('input', (e) => this._onInput(e.target.value));
  },

  _onInput(value) {
    const trimmed = value.trim();
    clearTimeout(this._timer);

    // Cleared — reset search
    if (trimmed.length === 0) {
      this._setHint('Type at least 3 characters to search');
      App.onSearchChange('');
      return;
    }

    // Not enough characters yet
    if (trimmed.length < CONFIG.MIN_SEARCH) {
      const remaining = CONFIG.MIN_SEARCH - trimmed.length;
      this._setHint(`${remaining} more character(s) needed to search...`);
      return;
    }

    // Ready to search — debounce
    this._setHint('Searching...');
    this._timer = setTimeout(() => {
      App.onSearchChange(trimmed);
    }, CONFIG.SEARCH_DELAY);
  },

  // Update the hint text below the search bar
  setResultHint(search, totalCount) {
    if (search.length >= CONFIG.MIN_SEARCH) {
      this._setHint(`Found ${totalCount} result(s) for "${search}"`);
    } else {
      this._setHint('Type at least 3 characters to search');
    }
  },

  _setHint(text) {
    document.getElementById('searchHint').textContent = text;
  },

};

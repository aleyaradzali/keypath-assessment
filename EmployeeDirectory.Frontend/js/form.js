// ─────────────────────────────────────────
// form.js
// Handles the Add Employee form:
// - 3 submission formats (JSON, Form, Query)
// - validation
// - success / error alerts
// ─────────────────────────────────────────

const Form = {

  _currentTab: 'json',

  // Call once on page load
  init() {
    this._populateDepartments();
    this._populatePageSizes();
  },

  // Fill department dropdown from config
  _populateDepartments() {
    const select = document.getElementById('fDept');
    CONFIG.DEPARTMENTS.forEach(dept => {
      const option = document.createElement('option');
      option.value = dept;
      option.textContent = dept;
      select.appendChild(option);
    });
  },

  // Fill page size dropdown from config
  _populatePageSizes() {
    const select = document.getElementById('pageSizeSelect');
    select.innerHTML = '';
    CONFIG.PAGE_SIZES.forEach(size => {
      const option = document.createElement('option');
      option.value = size;
      option.textContent = size;
      select.appendChild(option);
    });
  },

  // Switch between JSON / Form / Query tabs
  switchTab(tab) {
    this._currentTab = tab;

    document.querySelectorAll('.tab').forEach(el => {
      el.classList.toggle('active', el.dataset.tab === tab);
    });

    const hints = {
      json:  'Submitting via: <strong>JSON body</strong> → POST /api/employees/json',
      form:  'Submitting via: <strong>Form Data (multipart)</strong> → POST /api/employees/form',
      query: 'Submitting via: <strong>Query String</strong> → POST /api/employees/query',
    };
    document.getElementById('tabHint').innerHTML = hints[tab];
  },

  // Collect and validate form values
  _getPayload() {
    const name     = document.getElementById('fName').value.trim();
    const email    = document.getElementById('fEmail').value.trim();
    const dept     = document.getElementById('fDept').value;
    const role     = document.getElementById('fRole').value.trim();
    const hireDate = document.getElementById('fHireDate').value;

    if (!name || !email || !dept || !role || !hireDate) {
      return { error: 'Please fill in all fields.' };
    }

    return { name, email, department: dept, role, hireDate };
  },

  // Submit form using the active tab's format
  async submit() {
    const payload = this._getPayload();

    if (payload.error) {
      Alert.show('alertAdd', payload.error, 'error');
      return;
    }

    try {
      if (this._currentTab === 'json') {
        await Api.createViaJson(payload);
      } else if (this._currentTab === 'form') {
        await Api.createViaForm(payload);
      } else {
        await Api.createViaQuery(payload);
      }

      Alert.show('alertAdd', `"${payload.name}" added successfully!`, 'success');
      this.clear();
      App.refresh(); // reload table

    } catch (err) {
      Alert.show('alertAdd', err.message, 'error');
    }
  },

  // Reset all form fields
  clear() {
    ['fName', 'fEmail', 'fRole', 'fHireDate'].forEach(id => {
      document.getElementById(id).value = '';
    });
    document.getElementById('fDept').value = '';
    Alert.hide('alertAdd');
  },

};

// ─────────────────────────────────────────
// Alert helper — used by form.js and app.js
// ─────────────────────────────────────────
const Alert = {

  show(id, message, type, duration = 4000) {
    const el = document.getElementById(id);
    el.textContent = message;
    el.className   = `alert alert-${type}`;
    el.style.display = 'block';
    if (duration) setTimeout(() => this.hide(id), duration);
  },

  hide(id) {
    document.getElementById(id).style.display = 'none';
  },

};

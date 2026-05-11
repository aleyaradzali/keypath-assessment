// ─────────────────────────────────────────
// pagination.js
// Renders pagination controls and page info.
// Calls App.goPage() on button click.
// ─────────────────────────────────────────

const Pagination = {

  render({ totalCount, currentPage, pageSize, totalPages }) {
    this._renderPageInfo(totalCount, currentPage, pageSize);
    this._renderControls(currentPage, totalPages);
  },

  _renderPageInfo(totalCount, currentPage, pageSize) {
    const from = totalCount === 0 ? 0 : (currentPage - 1) * pageSize + 1;
    const to   = Math.min(currentPage * pageSize, totalCount);
    document.getElementById('pageInfo').textContent =
      `Showing ${from}–${to} of ${totalCount} employees`;
  },

  _renderControls(currentPage, totalPages) {
    const controls = document.getElementById('pageControls');
    let html = '';

    // Previous button
    html += `
      <button class="page-btn" onclick="App.goPage(${currentPage - 1})"
        ${currentPage === 1 ? 'disabled' : ''}>‹</button>`;

    // Page number buttons — with ellipsis for large page counts
    for (let i = 1; i <= totalPages; i++) {
      const isFarFromCurrent = Math.abs(i - currentPage) > 1;
      const isNotEdge        = i > 2 && i < totalPages - 1;

      if (totalPages > 7 && isFarFromCurrent && isNotEdge) {
        // Show ellipsis at boundary positions only
        if (i === 3 || i === totalPages - 2) {
          html += `<span class="page-ellipsis">…</span>`;
        }
        continue;
      }

      html += `
        <button class="page-btn ${i === currentPage ? 'active' : ''}"
          onclick="App.goPage(${i})">${i}</button>`;
    }

    // Next button
    html += `
      <button class="page-btn" onclick="App.goPage(${currentPage + 1})"
        ${currentPage === totalPages || totalPages === 0 ? 'disabled' : ''}>›</button>`;

    controls.innerHTML = html;
  },

};

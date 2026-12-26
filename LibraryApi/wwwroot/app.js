const $ = id => document.getElementById(id);
let token = '', email = '', role = '', catalog = [], currentView = 'catalog', submitHandler, toastTimer;
const icon = id => '<svg aria-hidden="true"><use href="#' + id + '"/></svg>';
function notify(message) {
  $('toast').textContent = message;
  $('toast').classList.add('show');
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => $('toast').classList.remove('show'), 3500);
}
async function api(path, options = {}) {
  const headers = { ...options.headers };
  if (options.body) headers['Content-Type'] = 'application/json';
  if (token) headers.Authorization = 'Bearer ' + token;
  const response = await fetch('/api/' + path, { ...options, headers });
  const raw = await response.text();
  let data;
  try { data = raw ? JSON.parse(raw) : null; } catch { data = raw; }
  if (!response.ok) {
    const validation = data?.errors ? Object.values(data.errors).flat().join(' ') : '';
    const message = typeof data === 'string' ? data : validation || data?.message || data?.title;
    throw new Error(message || (response.status === 401 || response.status === 403
      ? 'Sign in with an account that has access to this action.' : 'Request failed (' + response.status + ').'));
  }
  return data;
}
const json = (method, data) => ({ method, body: JSON.stringify(data) });
function cell(row, text) {
  const td = document.createElement('td');
  td.textContent = text;
  row.append(td);
  return td;
}
function button(text, action, disabled = false) {
  const b = document.createElement('button');
  b.type = 'button'; b.className = 'action'; b.textContent = text; b.disabled = disabled;
  b.addEventListener('click', action);
  return b;
}
function empty(body, columns, message) {
  const row = document.createElement('tr');
  const td = cell(row, message);
  td.colSpan = columns; td.className = 'empty'; body.append(row);
}
function badge(text, out) {
  const b = document.createElement('span'); b.className = 'badge' + (out ? ' out' : '');
  b.textContent = text; return b;
}
function renderBooks() {
  const term = $('search').value.trim().toLowerCase();
  const filtered = catalog.filter(b => (b.title + ' ' + b.author).toLowerCase().includes(term));
  const body = $('books'); body.replaceChildren();
  $('titleCount').textContent = catalog.length;
  $('availableCount').textContent = catalog.reduce((n, b) => n + b.availableCopies, 0);
  $('loanCount').textContent = catalog.reduce((n, b) => n + b.totalCopies - b.availableCopies, 0);
  if (!filtered.length) empty(body, 5, term ? 'No matching books.' : 'No books yet. Add a book to start the collection.');
  for (const b of filtered) {
    const row = document.createElement('tr');
    const title = cell(row, '');
    const box = document.createElement('div'); box.className = 'book-cell';
    const cover = document.createElement('span'); cover.className = 'cover'; cover.innerHTML = icon('book');
    const name = document.createElement('span'); name.textContent = b.title;
    box.append(cover, name); title.append(box);
    cell(row, b.author);
    cell(row, '').append(badge(b.availableCopies > 0 ? 'Available' : 'On loan', b.availableCopies === 0));
    cell(row, b.availableCopies + ' / ' + b.totalCopies);
    const actions = document.createElement('div'); actions.className = 'actions';
    actions.append(button('Borrow', () => borrowBook(b), b.availableCopies === 0));
    if (role === 'Admin') actions.append(button('Edit', () => editBook(b)), button('Delete', () => deleteBook(b)));
    cell(row, '').append(actions); body.append(row);
  }
  $('bookFoot').textContent = 'Showing ' + filtered.length + ' of ' + catalog.length + ' titles';
}
async function loadBooks() {
  try { catalog = await api('book'); renderBooks(); }
  catch (e) {
    $('books').replaceChildren(); empty($('books'), 5, 'Could not load the catalog. Check the API and database connection.');
    $('bookFoot').textContent = 'Catalog unavailable'; notify(e.message);
  }
}
function field(label, name, type = 'text', value = '', attrs = {}) {
  const l = document.createElement('label'); l.textContent = label; l.htmlFor = 'field-' + name;
  const input = document.createElement('input'); input.id = 'field-' + name;
  input.name = name; input.type = type; input.value = value; input.required = true;
  Object.assign(input, attrs); $('fields').append(l, input); return input;
}
function openDialog(title, submitText, setup, handler) {
  $('dialogTitle').textContent = title; $('submit').textContent = submitText;
  $('fields').replaceChildren(); $('formError').textContent = '';
  setup(); submitHandler = handler; $('dialog').showModal();
}
$('dialogForm').addEventListener('submit', async e => {
  e.preventDefault(); $('formError').textContent = ''; $('submit').disabled = true;
  try { await submitHandler(Object.fromEntries(new FormData(e.currentTarget))); }
  catch (err) { $('formError').textContent = err.message; }
  finally { $('submit').disabled = false; }
});
$('closeDialog').onclick = $('cancel').onclick = () => $('dialog').close();
function signIn(register = false, initialEmail = '') {
  openDialog(register ? 'Create member account' : 'Sign in', register ? 'Create account' : 'Sign in', () => {
    field('Email', 'email', 'email', initialEmail, { autocomplete: 'email' });
    field('Password', 'password', 'password', '', { minLength: 6, autocomplete: register ? 'new-password' : 'current-password' });
    const switcher = document.createElement('button');
    switcher.type = 'button'; switcher.className = 'action'; switcher.style.marginTop = '14px';
    switcher.textContent = register ? 'Already a member? Sign in' : 'New customer? Create an account';
    switcher.onclick = () => {
      const enteredEmail = $('field-email').value;
      $('dialog').close(); signIn(!register, enteredEmail);
    };
    $('fields').append(switcher);
  }, async data => {
    data.email = data.email.trim().toLowerCase();
    if (register) await api('auth/register', json('POST', data));
    let result;
    try { result = await api('auth/login', json('POST', data)); }
    catch (err) {
      if (register) { $('dialog').close(); notify('Account created. Please sign in.'); signIn(false, data.email); return; }
      throw err;
    }
    token = result.token; email = data.email; role = result.role || 'Member';
    updateAccount(); renderBooks();
    $('dialog').close(); notify(register ? 'Account created. You are signed in.' : 'Signed in.');
    if (currentView === 'loans') loadLoans();
  });
}
function updateAccount() {
  $('accountName').textContent = email;
  $('accountButton').innerHTML = icon('user') + (token ? ' Sign out' : ' Sign in');
  $('registerButton').hidden = !!token;
  $('addBook').hidden = role !== 'Admin' || currentView !== 'catalog';
  $('loansNav').hidden = role !== 'Admin';
}
$('registerButton').onclick = () => signIn(true);
$('accountButton').onclick = () => {
  if (!token) return signIn();
  token = ''; email = ''; role = ''; updateAccount(); notify('Signed out.');
  if (currentView === 'loans') showView('catalog');
  renderBooks();
};
function requireSession() {
  if (token) return true;
  signIn(); return false;
}
function editBook(book) {
  if (!requireSession()) return;
  openDialog(book ? 'Edit book' : 'Add a book', book ? 'Save changes' : 'Add book', () => {
    field('Title', 'title', 'text', book?.title || '');
    field('Author', 'author', 'text', book?.author || '');
    field('Total copies', 'totalCopies', 'number', book?.totalCopies ?? 1, { min: 1, max: 1000 });
    if (book) field('Available copies', 'availableCopies', 'number', book.availableCopies, { min: 0, max: 1000 });
  }, async data => {
    data.totalCopies = Number(data.totalCopies);
    if (book) data.availableCopies = Number(data.availableCopies);
    await api(book ? 'book/' + book.id : 'book', json(book ? 'PUT' : 'POST', data));
    $('dialog').close(); notify(book ? 'Book updated.' : 'Book added.'); await loadBooks();
  });
}
function deleteBook(book) {
  if (!requireSession()) return;
  openDialog('Delete book', 'Delete book', () => {
    const p = document.createElement('p');
    p.textContent = 'Delete ' + book.title + '? Books with loan history cannot be deleted.';
    $('fields').append(p);
  }, async () => {
    await api('book/' + book.id, { method: 'DELETE' });
    $('dialog').close(); notify('Book deleted.'); await loadBooks();
  });
}
function borrowBook(book) {
  if (!requireSession()) return;
  openDialog('Borrow ' + book.title, 'Borrow book', () => {
    field('Borrower name', 'borrower');
    field('Loan period (days)', 'days', 'number', 14, { min: 1, max: 90 });
  }, async data => {
    data.days = Number(data.days);
    await api('book/borrow/' + book.id, json('POST', data));
    $('dialog').close(); notify('Book borrowed.'); await loadBooks();
  });
}
async function loadLoans() {
  const body = $('loans'); body.replaceChildren();
  try {
    const loans = await api('loans?activeOnly=' + $('activeOnly').checked);
    if (!loans.length) empty(body, 5, 'No loan records found.');
    for (const loan of loans) {
      const row = document.createElement('tr');
      cell(row, loan.bookTitle); cell(row, loan.borrower);
      cell(row, new Date(loan.dueAt).toLocaleDateString());
      const overdue = !loan.returnedAt && new Date(loan.dueAt) < new Date();
      cell(row, '').append(badge(loan.returnedAt ? 'Returned' : overdue ? 'Overdue' : 'On loan', overdue));
      const action = cell(row, '');
      if (!loan.returnedAt) action.append(button('Return', () => returnLoan(loan)));
      else action.textContent = '—';
      body.append(row);
    }
  } catch (e) { empty(body, 5, 'Loan records are available to administrators.'); notify(e.message); }
}
function returnLoan(loan) {
  openDialog('Return book', 'Confirm return', () => {
    const p = document.createElement('p');
    p.textContent = 'Mark ' + loan.bookTitle + ' as returned by ' + loan.borrower + '?'; $('fields').append(p);
  }, async () => {
    await api('loans/' + loan.id + '/return', { method: 'POST' });
    $('dialog').close(); notify('Book returned.'); await loadLoans(); await loadBooks();
  });
}
function showView(view) {
  if (view === 'loans' && !requireSession()) return;
  currentView = view;
  const isCatalog = view === 'catalog';
  $('catalogView').hidden = !isCatalog; $('loansView').hidden = isCatalog;
  $('catalogNav').classList.toggle('active', isCatalog); $('loansNav').classList.toggle('active', !isCatalog);
  $('addBook').hidden = !isCatalog || role !== 'Admin';
  $('crumb').textContent = isCatalog ? 'Catalog' : 'Loan desk';
  $('pageTitle').textContent = isCatalog ? 'Book catalog' : 'Loan desk';
  $('pageDesc').textContent = isCatalog ? 'Browse the collection and manage book availability.' : 'Track due dates and returns across the collection.';
  if (!isCatalog) loadLoans();
}
$('catalogNav').onclick = () => showView('catalog');
$('loansNav').onclick = () => showView('loans');
$('addBook').onclick = () => editBook();
$('search').addEventListener('input', renderBooks);
$('activeOnly').onchange = loadLoans;
loadBooks();
updateAccount();

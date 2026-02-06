const apiBase = "/api/employees";
const rowsContainer = document.getElementById("employeeRows");
const statusMessage = document.getElementById("statusMessage");
const form = document.getElementById("employeeForm");
const cancelButton = document.getElementById("cancelButton");
const saveButton = document.getElementById("saveButton");
const logoutButton = document.getElementById("logoutButton");

let editId = null;

const setStatus = (message) => {
  statusMessage.textContent = message;
};

const clearForm = () => {
  form.reset();
  editId = null;
  saveButton.textContent = "Add Employee";
};

const fillForm = (employee) => {
  form.name.value = employee.name;
  form.email.value = employee.email;
  form.department.value = employee.department;
  editId = employee.id;
  saveButton.textContent = "Update Employee";
};

const renderRows = (employees) => {
  rowsContainer.innerHTML = "";

  if (!employees.length) {
    rowsContainer.innerHTML = "<tr><td colspan=\"4\">No employees yet. Add one above.</td></tr>";
    return;
  }

  employees.forEach((employee) => {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${employee.name}</td>
      <td>${employee.email}</td>
      <td>${employee.department}</td>
      <td class="actions">
        <button class="secondary" data-action="edit" data-id="${employee.id}">Edit</button>
        <button class="danger" data-action="delete" data-id="${employee.id}">Delete</button>
      </td>
    `;
    rowsContainer.appendChild(row);
  });
};

const getToken = () => localStorage.getItem("authToken");

const authHeaders = () => ({
  Authorization: `Bearer ${getToken()}`,
});

const requireToken = () => {
  if (!getToken()) {
    window.location.href = "/Login";
    return false;
  }

  return true;
};

const fetchEmployees = async () => {
  try {
    setStatus("Loading employees...");
    const response = await fetch(apiBase, {
      headers: authHeaders(),
    });
    if (response.status === 401) {
      window.location.href = "/Login";
      return;
    }
    const employees = await response.json();
    renderRows(employees);
    setStatus(`${employees.length} employee(s) loaded.`);
  } catch (error) {
    setStatus("Unable to load employees.");
  }
};

const saveEmployee = async (payload) => {
  const url = editId ? `${apiBase}/${editId}` : apiBase;
  const method = editId ? "PUT" : "POST";

  const response = await fetch(url, {
    method,
    headers: {
      "Content-Type": "application/json",
      ...authHeaders(),
    },
    body: JSON.stringify(payload),
  });

  if (!response.ok) {
    throw new Error("Save failed");
  }
};

const deleteEmployee = async (id) => {
  const response = await fetch(`${apiBase}/${id}`, {
    method: "DELETE",
    headers: authHeaders(),
  });

  if (!response.ok) {
    throw new Error("Delete failed");
  }
};

if (rowsContainer && statusMessage && form && cancelButton && saveButton) {
  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const payload = {
      name: form.name.value.trim(),
      email: form.email.value.trim(),
      department: form.department.value.trim(),
    };

    try {
      await saveEmployee(payload);
      clearForm();
      await fetchEmployees();
    } catch (error) {
      setStatus("Unable to save employee.");
    }
  });

  cancelButton.addEventListener("click", () => {
    clearForm();
  });

  rowsContainer.addEventListener("click", async (event) => {
    const target = event.target;
    if (!(target instanceof HTMLButtonElement)) {
      return;
    }

    const id = Number(target.dataset.id);
    if (!id) {
      return;
    }

    if (target.dataset.action === "edit") {
      try {
        const response = await fetch(`${apiBase}/${id}`, {
          headers: authHeaders(),
        });
        if (!response.ok) {
          throw new Error("Not found");
        }
        const employee = await response.json();
        fillForm(employee);
        setStatus(`Editing ${employee.name}.`);
      } catch (error) {
        setStatus("Unable to load employee for editing.");
      }
    }

    if (target.dataset.action === "delete") {
      try {
        await deleteEmployee(id);
        await fetchEmployees();
      } catch (error) {
        setStatus("Unable to delete employee.");
      }
    }
  });

  logoutButton?.addEventListener("click", () => {
    localStorage.removeItem("authToken");
    localStorage.removeItem("authRole");
    localStorage.removeItem("authName");
    window.location.href = "/Login";
  });

  if (requireToken()) {
    fetchEmployees();
  }
}

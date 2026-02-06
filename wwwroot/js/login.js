const loginForm = document.getElementById("loginForm");
const loginStatus = document.getElementById("loginStatus");

const setLoginStatus = (message, isError = false) => {
  loginStatus.textContent = message;
  loginStatus.classList.toggle("error", isError);
};

loginForm.addEventListener("submit", async (event) => {
  event.preventDefault();
  const payload = {
    username: loginForm.username.value.trim(),
    password: loginForm.password.value.trim(),
  };

  try {
    const response = await fetch("/api/auth/login", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(payload),
    });

    if (!response.ok) {
      throw new Error("Unauthorized");
    }

    const data = await response.json();
    localStorage.setItem("authToken", data.token);
    localStorage.setItem("authRole", data.role);
    localStorage.setItem("authName", data.name);
    setLoginStatus(`Welcome ${data.name}. Redirecting...`, false);
    setTimeout(() => {
      window.location.href = "/Index";
    }, 600);
  } catch (error) {
    setLoginStatus("Invalid credentials. Try again.", true);
  }
});

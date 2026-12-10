
let form = document.getElementById("loginForm");
let result = document.getElementById("result");

form.addEventListener("submit", function(event) {

    event.preventDefault();

    let username = document.getElementById("username").value;
    let password = document.getElementById("password").value;

    if (username.trim() === "") {
        result.textContent = "Please enter a username.";
        result.style.color = "red";
        return;
    }

    if (password.trim() === "") {
        result.textContent = "Please enter a password.";
        result.style.color = "red";
        return;
    }

    result.textContent = "Welcome, " + username;
    result.style.color = "green";
});

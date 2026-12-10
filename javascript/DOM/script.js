var a = 0;

function incrementA() {
    a++;
    console.log(a);
    document.getElementById("count").textContent = a;
}

let button = document.getElementById("myButton");
button.innerHTML = "Click me to increment A";
button.addEventListener("click", incrementA);

let heading = document.getElementById("head");
heading.textContent = "This is a heading";

let button2 = document.getElementById("myButton2");
button2.innerHTML = "Click me to change the background color";

button2.addEventListener("click", function() {
    document.body.style.backgroundColor = "yellow";
});

let button3 = document.getElementById("myButton3");
button3.innerHTML = "Double-click me to change text color";

button3.addEventListener("dblclick", function() {
    document.body.style.color = "blue";
    document.body.style.backgroundColor = "lightblue";
    document.body.style.fontSize = "50px";
});

button3.addEventListener("mouseover", function() {
    document.body.style.backgroundColor = "lightgray";
    document.body.style.fontSize = "30px";
});

let text = document.getElementById("text");

text.addEventListener("keydown", function(event) {
    document.getElementById("char").textContent = event.key;
    if (event.key === "4") {
        document.body.style.backgroundColor = "purple";
        document.body.style.color = "white";
        document.body.style.fontSize = "40px";
    }
});
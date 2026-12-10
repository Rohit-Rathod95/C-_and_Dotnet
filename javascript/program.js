console.log("Hello");
console.info("This is an info message");
console.warn("This is Warning");
function great() {
    console.log("Hello");
}
great();
function add(a, b) {
    console.log(a + b);
}
add(5, 10);

function square(num) {
    return num * num;
}
const result = square(4);
console.log("The square of 4 is: " + result);

// const square=(num)=> {
//     return num * num;
// }
// const result2 = square(5);
// console.log("The square of 5 is: " + result2);

const add1=(a,b) => {
    return a+b;
}
var result3 = add1(10, 15);
console.log("The sum of 10 and 15 is: " + result3);  

if (result3 >= 20) {
    console.log("The result is greater than or equal to 20");
}
else {
    console.log("The result is less than 20");
} 


for(let i=2; i<=10; i+=2) {
    console.log(i);
}  

while (result3 < 50) {
    console.log("Result is less than 50, current value: " + result3);
    result3 += 5; 
}

var fruit1="apple";
var fruit2="banana";
var fruit3="cherry";
console.log(`Fruit 1: ${fruit1}, Fruit 2: ${fruit2}, Fruit 3: ${fruit3}`);  

let fruits = ["apple", "banana", "cherry"];
let [firstFruit, secondFruit, thirdFruit] = fruits;
console.log(`First Fruit: ${firstFruit}, Second Fruit: ${secondFruit}, Third Fruit: ${thirdFruit}`);

let user= {
    name: "John Doe",
    age: 30,
    email: "john.doe@example.com"
}
let {Username, age, email} = user;
console.log(`Name: ${Username}, Age: ${age}, Email: ${email}`);

let arr1 = [1, 2, 3];
let arr2= [...arr1];
arr2.push(4);
console.log("Array 1: " + arr1);
console.log("Array 2: " + arr2);

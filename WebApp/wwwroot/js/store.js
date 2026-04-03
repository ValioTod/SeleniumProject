// ============================================
// store.js - Handles all the data and logic
// for the local demo shop (no backend needed)
// ============================================

// === PRODUCT CATALOG ===
var PRODUCTS = [
    {
        id: 1,
        name: "Computing and Internet",
        price: 10.00,
        category: "Books",
        description: "A great book about computing and internet technologies"
    },
    {
        id: 2,
        name: "Fiction",
        price: 25.00,
        category: "Books",
        description: "A wonderful fiction novel for all ages"
    },
    {
        id: 3,
        name: "Science Book",
        price: 12.00,
        category: "Books",
        description: "Explore the world of science and computing"
    },
    {
        id: 4,
        name: "Build your own computer",
        price: 800.00,
        category: "Computers",
        description: "Step by step guide to build your own computer from scratch"
    },
    {
        id: 5,
        name: "Laptop",
        price: 1500.00,
        category: "Computers",
        description: "A high-end laptop computer for professionals"
    }
];

// === USER MANAGEMENT ===

// Sets up the store with a default user (runs on every page load)
function initStore() {
    var users = getUsers();
    if (users.length === 0) {
        // Pre-seed a default test user so login tests work right away
        users.push({
            firstName: "Test",
            lastName: "User",
            email: "testuser@mail.com",
            password: "TestPass123!",
            gender: "Male"
        });
        saveUsers(users);
    }
}

function getUsers() {
    return JSON.parse(localStorage.getItem("users") || "[]");
}

function saveUsers(users) {
    localStorage.setItem("users", JSON.stringify(users));
}

// Tries to register a new user. Returns { success: true } or { success: false, errors: [...] }
function registerUser(data) {
    var errors = [];

    // Check for empty required fields
    if (!data.firstName || data.firstName.trim() === "") errors.push("First name is required");
    if (!data.lastName || data.lastName.trim() === "") errors.push("Last name is required");
    if (!data.email || data.email.trim() === "") errors.push("Email is required");
    if (!data.password || data.password.trim() === "") errors.push("Password is required");

    // Check password match
    if (data.password && data.confirmPassword && data.password !== data.confirmPassword) {
        errors.push("The password and confirmation password do not match.");
    }

    // Check if email already exists
    if (data.email && data.email.trim() !== "") {
        var users = getUsers();
        var exists = users.some(function (u) { return u.email === data.email; });
        if (exists) {
            errors.push("The specified email already exists");
        }
    }

    if (errors.length > 0) {
        return { success: false, errors: errors };
    }

    // Save the new user
    var users = getUsers();
    users.push({
        firstName: data.firstName,
        lastName: data.lastName,
        email: data.email,
        password: data.password,
        gender: data.gender
    });
    saveUsers(users);

    return { success: true };
}

// Tries to log in. Returns { success: true } or { success: false, error: "..." }
function loginUser(email, password) {
    if (!email || !password || email.trim() === "" || password.trim() === "") {
        return { success: false, error: "Login was unsuccessful. Please correct the errors and try again." };
    }

    var users = getUsers();
    var user = users.find(function (u) { return u.email === email && u.password === password; });

    if (user) {
        localStorage.setItem("currentUser", JSON.stringify({ email: user.email, firstName: user.firstName }));
        return { success: true };
    }

    return { success: false, error: "Login was unsuccessful. Please correct the errors and try again." };
}

function getCurrentUser() {
    var data = localStorage.getItem("currentUser");
    if (data) return JSON.parse(data);
    return null;
}

function isLoggedIn() {
    return getCurrentUser() !== null;
}

function logoutUser() {
    localStorage.removeItem("currentUser");
}

// === CART MANAGEMENT ===

function getCart() {
    return JSON.parse(localStorage.getItem("cart") || "[]");
}

function saveCart(cart) {
    localStorage.setItem("cart", JSON.stringify(cart));
}

// Adds a product to cart (or increments quantity if it already exists)
function addToCart(item) {
    var cart = getCart();
    var existing = cart.find(function (c) { return c.name === item.name; });
    if (existing) {
        existing.quantity += item.quantity;
    } else {
        cart.push({ name: item.name, price: item.price, quantity: item.quantity });
    }
    saveCart(cart);
    updateNavBar();
}

// Adds a product by its ID from the catalog
function addProductToCart(productId) {
    var product = PRODUCTS.find(function (p) { return p.id === productId; });
    if (product) {
        addToCart({ name: product.name, price: product.price, quantity: 1 });
    }
}

function getCartCount() {
    var cart = getCart();
    var total = 0;
    cart.forEach(function (item) { total += item.quantity; });
    return total;
}

// === SEARCH ===

// Searches products by name (and optionally description, category, price range)
function searchProducts(term, options) {
    var results = PRODUCTS.slice(); // copy

    // Filter by category if specified
    if (options && options.category && options.category !== "") {
        results = results.filter(function (p) {
            return p.category === options.category;
        });
    }

    // Filter by price range
    if (options && options.priceFrom !== undefined && options.priceFrom !== "") {
        var minPrice = parseFloat(options.priceFrom);
        results = results.filter(function (p) { return p.price >= minPrice; });
    }
    if (options && options.priceTo !== undefined && options.priceTo !== "") {
        var maxPrice = parseFloat(options.priceTo);
        results = results.filter(function (p) { return p.price <= maxPrice; });
    }

    // Filter by search term (name, and optionally description)
    if (term && term.trim() !== "") {
        var lowerTerm = term.trim().toLowerCase();
        results = results.filter(function (p) {
            var nameMatch = p.name.toLowerCase().indexOf(lowerTerm) !== -1;
            var descMatch = false;
            if (options && options.searchInDescriptions) {
                descMatch = p.description.toLowerCase().indexOf(lowerTerm) !== -1;
            }
            return nameMatch || descMatch;
        });
    }

    return results;
}

// === NAV BAR ===

// Updates the header links based on whether user is logged in
function updateNavBar() {
    var linksDiv = document.getElementById("header-links");
    if (!linksDiv) return;

    var user = getCurrentUser();
    var cartCount = getCartCount();

    if (user) {
        linksDiv.innerHTML =
            '<a href="javascript:void(0)" class="account">' + user.email + '</a> ' +
            '<a href="javascript:void(0)" class="ico-logout" onclick="logoutAndRedirect()">Log out</a> ' +
            '<a href="/cart.html" class="ico-cart">Shopping cart <span class="cart-qty">(' + cartCount + ')</span></a>';
    } else {
        linksDiv.innerHTML =
            '<a href="/register.html" class="ico-register">Register</a> ' +
            '<a href="/login.html" class="ico-login">Login</a> ' +
            '<a href="/cart.html" class="ico-cart">Shopping cart <span class="cart-qty">(' + cartCount + ')</span></a>';
    }
}

function logoutAndRedirect() {
    logoutUser();
    window.location.href = "/index.html";
}

// === INIT (runs on every page) ===
initStore();
updateNavBar();

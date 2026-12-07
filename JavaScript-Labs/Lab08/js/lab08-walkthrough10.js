/* =====================================================
   STEP 1 - Tạo object bằng new Object()
=====================================================

var order = new Object();

order.product = "Self Portrait in a Straw Hat";
order.price = 15.0;
order.quantity = 2;

order.total = function() {
    return this.price * this.quantity;
};

document.write("Product=" + order.product);
document.write("<br>Price=" + order.price);
document.write("<br>Quantity=" + order.quantity);
document.write("<br>Total=" + order.total());

*/

/* =====================================================
   STEP 3 - Xem property function thay vì gọi function
=====================================================

document.write("<br>Total=" + order.total);

*/

/* =====================================================
   STEP 4 - Object rỗng bằng {}
=====================================================

var order = {};

order.product = "Self Portrait in a Straw Hat";
order.price = 15.0;
order.quantity = 2;

order.total = function() {
    return this.price * this.quantity;
};

*/

/* =====================================================
   STEP 5 - Bracket Notation
=====================================================

var order = {};

order["product"] = "Self Portrait in a Straw Hat";
order["price"] = 15.0;
order["quantity"] = 2;

order["total"] = function() {
    return this.price * this.quantity;
};

*/


/* =====================================================
   STEP 6 - Object Literal
=====================================================

var order = {
    product: "Self Portrait in a Straw Hat",
    price: 15.0,
    quantity: 2,

    total: function() {
        return this.price * this.quantity;
    }
};

*/


/* =====================================================
   STEP 7 + 8 + 10 + 11
   Constructor Function 
===================================================== */

function order(product, price, quantity) {

    this.product = product;
    this.price = price;
    this.quantity = quantity;

    this.total = function() {
        return this.price * this.quantity;
    },

    this.output = function() {
        document.write("<p>Product=" + this.product);
        document.write("<br>Price=" + this.price);
        document.write("<br>Quantity=" + this.quantity);
        document.write("<br>Total=" + this.total());
    }

}

var example1 =
    new order("Self Portrait in a Straw Hat", 15, 2);

var example2 =
    new order("Untitled #23", 10, 4);

example1.output();
example2.output();
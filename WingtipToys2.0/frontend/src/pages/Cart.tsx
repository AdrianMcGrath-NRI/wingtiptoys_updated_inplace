import { Link } from "react-router-dom";
import { Card, Button, Table, Form, Spinner } from "react-bootstrap";
import { useCart } from "../contexts/CartContext";

const Cart = () => {
  const { cart, isLoading, updateQuantity, removeItem } = useCart();

  const handleQuantityChange = async (itemId: string, quantity: number) => {
    if (quantity < 1) return;
    try {
      await updateQuantity(itemId, quantity);
    } catch (error) {
      console.error("Failed to update quantity:", error);
    }
  };

  const handleRemove = async (itemId: string) => {
    try {
      await removeItem(itemId);
    } catch (error) {
      console.error("Failed to remove item:", error);
    }
  };

  if (isLoading) {
    return (
      <div className="text-center py-5">
        <Spinner animation="border" />
      </div>
    );
  }

  if (!cart || cart.items.length === 0) {
    return (
      <Card>
        <Card.Body className="text-center py-5">
          <h3>Your cart is empty</h3>
          <p>Start shopping to add items to your cart!</p>
          <Link to="/products">
            <Button variant="primary">Browse Products</Button>
          </Link>
        </Card.Body>
      </Card>
    );
  }

  return (
    <>
      <h1 className="mb-4">Shopping Cart</h1>

      <Card>
        <Card.Body>
          <Table responsive>
            <thead>
              <tr>
                <th>Product</th>
                <th>Price</th>
                <th>Quantity</th>
                <th>Total</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {cart.items.map((item) => (
                <tr key={item.itemId}>
                  <td>
                    <div className="d-flex align-items-center">
                      <img
                        src={item.imagePath || "/placeholder.png"}
                        alt={item.productName}
                        style={{
                          width: "60px",
                          height: "60px",
                          objectFit: "cover",
                          marginRight: "10px",
                        }}
                      />
                      <Link to={`/products/${item.productId}`}>
                        {item.productName}
                      </Link>
                    </div>
                  </td>
                  <td>${item.unitPrice?.toFixed(2)}</td>
                  <td>
                    <Form.Control
                      type="number"
                      min="1"
                      value={item.quantity}
                      onChange={(e) =>
                        handleQuantityChange(
                          item.itemId,
                          Number(e.target.value)
                        )
                      }
                      style={{ width: "80px" }}
                    />
                  </td>
                  <td>${item.total.toFixed(2)}</td>
                  <td>
                    <Button
                      variant="danger"
                      size="sm"
                      onClick={() => handleRemove(item.itemId)}
                    >
                      Remove
                    </Button>
                  </td>
                </tr>
              ))}
            </tbody>
            <tfoot>
              <tr>
                <td colSpan={3} className="text-end">
                  <strong>Total:</strong>
                </td>
                <td colSpan={2}>
                  <strong>${cart.total.toFixed(2)}</strong>
                </td>
              </tr>
            </tfoot>
          </Table>

          <div className="d-flex justify-content-between mt-3">
            <Link to="/products">
              <Button variant="outline-secondary">Continue Shopping</Button>
            </Link>
            <Link to="/checkout">
              <Button variant="primary" size="lg">
                Proceed to Checkout
              </Button>
            </Link>
          </div>
        </Card.Body>
      </Card>
    </>
  );
};

export default Cart;

import { useQuery } from "@tanstack/react-query";
import { Link } from "react-router-dom";
import { Card, Table, Badge, Spinner, Alert, Button } from "react-bootstrap";
import { orderService } from "../services/orderService";

const Orders = () => {
  const {
    data: orders,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["orders"],
    queryFn: orderService.getOrders,
  });

  if (isLoading) {
    return (
      <div className="text-center py-5">
        <Spinner animation="border" />
      </div>
    );
  }

  if (error) {
    return <Alert variant="danger">Error loading orders</Alert>;
  }

  if (!orders || orders.length === 0) {
    return (
      <Card>
        <Card.Body className="text-center py-5">
          <h3>No orders yet</h3>
          <p>Start shopping to create your first order!</p>
          <Link to="/products">
            <Button variant="primary">Browse Products</Button>
          </Link>
        </Card.Body>
      </Card>
    );
  }

  return (
    <>
      <h1 className="mb-4">My Orders</h1>

      <Card>
        <Card.Body>
          <Table responsive hover>
            <thead>
              <tr>
                <th>Order #</th>
                <th>Date</th>
                <th>Items</th>
                <th>Total</th>
                <th>Status</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {orders.map((order) => (
                <tr key={order.orderId}>
                  <td>#{order.orderId}</td>
                  <td>{new Date(order.orderDate).toLocaleDateString()}</td>
                  <td>{order.orderDetails.length} items</td>
                  <td>${order.total.toFixed(2)}</td>
                  <td>
                    <Badge bg={order.hasBeenShipped ? "success" : "warning"}>
                      {order.hasBeenShipped ? "Shipped" : "Processing"}
                    </Badge>
                  </td>
                  <td>
                    <Link to={`/orders/${order.orderId}`}>
                      <Button variant="outline-primary" size="sm">
                        View Details
                      </Button>
                    </Link>
                  </td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card.Body>
      </Card>
    </>
  );
};

export default Orders;

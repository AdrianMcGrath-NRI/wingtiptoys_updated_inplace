import { useParams, useNavigate } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import {
  Card,
  Table,
  Badge,
  Spinner,
  Alert,
  Button,
  Row,
  Col,
} from "react-bootstrap";
import { orderService } from "../services/orderService";

const OrderDetail = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const {
    data: order,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["order", id],
    queryFn: () => orderService.getOrder(Number(id)),
    enabled: !!id,
  });

  if (isLoading) {
    return (
      <div className="text-center py-5">
        <Spinner animation="border" />
      </div>
    );
  }

  if (error || !order) {
    return (
      <Alert variant="danger">
        Order not found
        <Button variant="link" onClick={() => navigate("/orders")}>
          Back to Orders
        </Button>
      </Alert>
    );
  }

  return (
    <>
      <Button
        variant="outline-secondary"
        onClick={() => navigate("/orders")}
        className="mb-3"
      >
        ← Back to Orders
      </Button>

      <h1 className="mb-4">Order #{order.orderId}</h1>

      <Row>
        <Col md={8}>
          <Card className="mb-4">
            <Card.Body>
              <h4 className="mb-3">Order Items</h4>
              <Table>
                <thead>
                  <tr>
                    <th>Product</th>
                    <th>Price</th>
                    <th>Quantity</th>
                    <th>Total</th>
                  </tr>
                </thead>
                <tbody>
                  {order.orderDetails.map((detail) => (
                    <tr key={detail.orderDetailId}>
                      <td>{detail.productName}</td>
                      <td>${detail.unitPrice?.toFixed(2)}</td>
                      <td>{detail.quantity}</td>
                      <td>${detail.total.toFixed(2)}</td>
                    </tr>
                  ))}
                </tbody>
                <tfoot>
                  <tr>
                    <td colSpan={3} className="text-end">
                      <strong>Total:</strong>
                    </td>
                    <td>
                      <strong>${order.total.toFixed(2)}</strong>
                    </td>
                  </tr>
                </tfoot>
              </Table>
            </Card.Body>
          </Card>
        </Col>

        <Col md={4}>
          <Card className="mb-3">
            <Card.Body>
              <h5>Order Status</h5>
              <Badge
                bg={order.hasBeenShipped ? "success" : "warning"}
                className="mb-3"
              >
                {order.hasBeenShipped ? "Shipped" : "Processing"}
              </Badge>
              <p className="mb-1">
                <small className="text-muted">Order Date:</small>
                <br />
                {new Date(order.orderDate).toLocaleString()}
              </p>
              {order.paymentTransactionId && (
                <p className="mb-0">
                  <small className="text-muted">Transaction ID:</small>
                  <br />
                  {order.paymentTransactionId}
                </p>
              )}
            </Card.Body>
          </Card>

          <Card>
            <Card.Body>
              <h5>Shipping Address</h5>
              <p className="mb-0">
                {order.firstName} {order.lastName}
                <br />
                {order.address}
                <br />
                {order.city}, {order.state} {order.postalCode}
                <br />
                {order.country}
              </p>
              {order.phone && (
                <p className="mt-2 mb-0">
                  <small className="text-muted">Phone:</small> {order.phone}
                </p>
              )}
              <p className="mt-2 mb-0">
                <small className="text-muted">Email:</small> {order.email}
              </p>
            </Card.Body>
          </Card>
        </Col>
      </Row>
    </>
  );
};

export default OrderDetail;

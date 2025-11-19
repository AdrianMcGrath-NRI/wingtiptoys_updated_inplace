import { useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { Row, Col, Card, Button, Spinner, Alert, Form } from "react-bootstrap";
import { productService } from "../services/productService";
import { useCart } from "../contexts/CartContext";

const ProductDetail = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { addToCart } = useCart();
  const [quantity, setQuantity] = useState(1);
  const [isAdding, setIsAdding] = useState(false);
  const [successMessage, setSuccessMessage] = useState("");

  const {
    data: product,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["product", id],
    queryFn: () => productService.getProduct(Number(id)),
    enabled: !!id,
  });

  const handleAddToCart = async () => {
    if (!product) return;

    setIsAdding(true);
    setSuccessMessage("");

    try {
      await addToCart({ productId: product.productID, quantity });
      setSuccessMessage("Product added to cart!");
      setTimeout(() => setSuccessMessage(""), 3000);
    } catch (error) {
      console.error("Failed to add to cart:", error);
    } finally {
      setIsAdding(false);
    }
  };

  if (isLoading) {
    return (
      <div className="text-center py-5">
        <Spinner animation="border" />
      </div>
    );
  }

  if (error || !product) {
    return (
      <Alert variant="danger">
        Product not found
        <Button variant="link" onClick={() => navigate("/products")}>
          Back to Products
        </Button>
      </Alert>
    );
  }

  return (
    <>
      <Button
        variant="outline-secondary"
        onClick={() => navigate(-1)}
        className="mb-3"
      >
        ← Back
      </Button>

      <Row>
        <Col md={6}>
          <Card>
            <Card.Img
              src={product.imagePath || "/placeholder.png"}
              alt={product.productName}
              style={{ height: "400px", objectFit: "cover" }}
            />
          </Card>
        </Col>
        <Col md={6}>
          <h1>{product.productName}</h1>
          <p className="text-muted">{product.categoryName}</p>
          <h2 className="text-primary mb-4">
            ${product.unitPrice?.toFixed(2)}
          </h2>

          <p>{product.description}</p>

          {successMessage && <Alert variant="success">{successMessage}</Alert>}

          <Form.Group className="mb-3">
            <Form.Label>Quantity</Form.Label>
            <Form.Control
              type="number"
              min="1"
              value={quantity}
              onChange={(e) => setQuantity(Number(e.target.value))}
              style={{ width: "100px" }}
            />
          </Form.Group>

          <Button
            variant="primary"
            size="lg"
            onClick={handleAddToCart}
            disabled={isAdding}
          >
            {isAdding ? "Adding..." : "Add to Cart"}
          </Button>
        </Col>
      </Row>
    </>
  );
};

export default ProductDetail;

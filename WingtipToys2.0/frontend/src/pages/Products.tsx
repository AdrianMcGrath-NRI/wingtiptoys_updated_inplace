import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { Link } from "react-router-dom";
import { Row, Col, Card, Button, Spinner, Alert, Form } from "react-bootstrap";
import { productService } from "../services/productService";
import { categoryService } from "../services/categoryService";

const Products = () => {
  const [selectedCategory, setSelectedCategory] = useState<
    number | undefined
  >();
  const [searchTerm, setSearchTerm] = useState("");

  const { data: categories } = useQuery({
    queryKey: ["categories"],
    queryFn: categoryService.getCategories,
  });

  const {
    data: products,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["products", selectedCategory, searchTerm],
    queryFn: () =>
      productService.getProducts({
        categoryId: selectedCategory,
        search: searchTerm || undefined,
      }),
  });

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
  };

  if (isLoading) {
    return (
      <div className="text-center py-5">
        <Spinner animation="border" />
      </div>
    );
  }

  if (error) {
    return <Alert variant="danger">Error loading products</Alert>;
  }

  return (
    <>
      <h1 className="mb-4">Products</h1>

      <Row className="mb-4">
        <Col md={8}>
          <Form onSubmit={handleSearch}>
            <Form.Control
              type="text"
              placeholder="Search products..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
            />
          </Form>
        </Col>
        <Col md={4}>
          <Form.Select
            value={selectedCategory || ""}
            onChange={(e) =>
              setSelectedCategory(
                e.target.value ? Number(e.target.value) : undefined
              )
            }
          >
            <option value="">All Categories</option>
            {categories?.map((category) => (
              <option key={category.categoryID} value={category.categoryID}>
                {category.categoryName}
              </option>
            ))}
          </Form.Select>
        </Col>
      </Row>

      <Row>
        {products && products.length > 0 ? (
          products.map((product) => (
            <Col key={product.productID} md={4} className="mb-4">
              <Card>
                <Card.Img
                  variant="top"
                  src={product.imagePath || "/placeholder.png"}
                  alt={product.productName}
                  style={{ height: "200px", objectFit: "cover" }}
                />
                <Card.Body>
                  <Card.Title>{product.productName}</Card.Title>
                  <Card.Text className="text-muted">
                    {product.categoryName}
                  </Card.Text>
                  <Card.Text>
                    {product.description.substring(0, 100)}
                    {product.description.length > 100 && "..."}
                  </Card.Text>
                  <div className="d-flex justify-content-between align-items-center">
                    <h5 className="mb-0">${product.unitPrice?.toFixed(2)}</h5>
                    <Link to={`/products/${product.productID}`}>
                      <Button variant="primary">View Details</Button>
                    </Link>
                  </div>
                </Card.Body>
              </Card>
            </Col>
          ))
        ) : (
          <Col>
            <Alert variant="info">
              No products found matching your criteria.
            </Alert>
          </Col>
        )}
      </Row>
    </>
  );
};

export default Products;

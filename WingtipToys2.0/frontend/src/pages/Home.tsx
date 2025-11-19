import { useQuery } from "@tanstack/react-query";
import { Link } from "react-router-dom";
import { Row, Col, Card, Button, Spinner, Alert } from "react-bootstrap";
import { productService } from "../services/productService";

const Home = () => {
  const {
    data: products,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["products", "featured"],
    queryFn: () => productService.getProducts({ featured: true }),
  });

  if (isLoading) {
    return (
      <div className="text-center py-5">
        <Spinner animation="border" />
      </div>
    );
  }

  if (error) {
    return <Alert variant="danger">Error loading featured products</Alert>;
  }

  return (
    <>
      <div className="jumbotron bg-light p-5 rounded-3 mb-4">
        <h1 className="display-4">Welcome to WingtipToys 2.0!</h1>
        <p className="lead">
          Discover our amazing collection of toys. From cars to planes, boats to
          rockets - we have it all!
        </p>
        <hr className="my-4" />
        <p>
          Browse our catalog and find the perfect toy for you or your loved
          ones.
        </p>
        <Link to="/products">
          <Button variant="primary" size="lg">
            Shop Now
          </Button>
        </Link>
      </div>

      <h2 className="mb-4">Featured Products</h2>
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
              No featured products available at the moment.
            </Alert>
          </Col>
        )}
      </Row>
    </>
  );
};

export default Home;

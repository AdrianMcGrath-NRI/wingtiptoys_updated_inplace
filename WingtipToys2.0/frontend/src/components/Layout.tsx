import { Outlet, Link, useNavigate } from "react-router-dom";
import { Container, Navbar, Nav, Badge, Button } from "react-bootstrap";
import { useAuth } from "../contexts/AuthContext";
import { useCart } from "../contexts/CartContext";

const Layout = () => {
  const { user, isAuthenticated, logout, isAdmin } = useAuth();
  const { cart } = useCart();
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate("/");
  };

  return (
    <>
      <Navbar bg="dark" variant="dark" expand="lg" className="mb-4">
        <Container>
          <Navbar.Brand as={Link} to="/">
            WingtipToys 2.0
          </Navbar.Brand>
          <Navbar.Toggle aria-controls="basic-navbar-nav" />
          <Navbar.Collapse id="basic-navbar-nav">
            <Nav className="me-auto">
              <Nav.Link as={Link} to="/">
                Home
              </Nav.Link>
              <Nav.Link as={Link} to="/products">
                Products
              </Nav.Link>
              {isAdmin() && (
                <Nav.Link as={Link} to="/admin/products">
                  Admin
                </Nav.Link>
              )}
            </Nav>
            <Nav>
              <Nav.Link as={Link} to="/cart" className="position-relative">
                <i className="bi bi-cart"></i> Cart
                {cart && cart.itemCount > 0 && (
                  <Badge
                    bg="danger"
                    pill
                    className="position-absolute top-0 start-100 translate-middle"
                  >
                    {cart.itemCount}
                  </Badge>
                )}
              </Nav.Link>

              {isAuthenticated ? (
                <>
                  <Nav.Link as={Link} to="/orders">
                    Orders
                  </Nav.Link>
                  <Nav.Link as={Link} to="/profile">
                    {user?.firstName || user?.email}
                  </Nav.Link>
                  <Button
                    variant="outline-light"
                    size="sm"
                    onClick={handleLogout}
                    className="ms-2"
                  >
                    Logout
                  </Button>
                </>
              ) : (
                <>
                  <Nav.Link as={Link} to="/login">
                    Login
                  </Nav.Link>
                  <Nav.Link as={Link} to="/register">
                    Register
                  </Nav.Link>
                </>
              )}
            </Nav>
          </Navbar.Collapse>
        </Container>
      </Navbar>

      <Container>
        <Outlet />
      </Container>

      <footer className="mt-5 py-4 bg-light">
        <Container>
          <p className="text-center text-muted mb-0">
            © 2025 WingtipToys 2.0 - All Rights Reserved
          </p>
        </Container>
      </footer>
    </>
  );
};

export default Layout;

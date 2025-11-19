import { Card } from 'react-bootstrap';
import { useAuth } from '../contexts/AuthContext';

const Profile = () => {
  const { user } = useAuth();

  if (!user) return null;

  return (
    <>
      <h1 className="mb-4">My Profile</h1>

      <Card>
        <Card.Body>
          <h5>Account Information</h5>
          <hr />
          
          <div className="mb-3">
            <strong>Email:</strong>
            <p className="mb-0">{user.email}</p>
          </div>

          {user.firstName && (
            <div className="mb-3">
              <strong>First Name:</strong>
              <p className="mb-0">{user.firstName}</p>
            </div>
          )}

          {user.lastName && (
            <div className="mb-3">
              <strong>Last Name:</strong>
              <p className="mb-0">{user.lastName}</p>
            </div>
          )}

          <div className="mb-0">
            <strong>Roles:</strong>
            <p className="mb-0">{user.roles.join(', ')}</p>
          </div>
        </Card.Body>
      </Card>
    </>
  );
};

export default Profile;

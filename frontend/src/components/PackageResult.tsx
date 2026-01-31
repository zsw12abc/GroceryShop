import type { CreateOrderResponse } from '../services/api';
import { Card, Badge, Row, Col } from 'react-bootstrap';

interface PackageResultProps {
  result: CreateOrderResponse;
}

export default function PackageResult({ result }: PackageResultProps) {
  const { packageAllocations, totalAmount } = result;

  // 按产品分组包裹
  const groupedPackages = packageAllocations.reduce((acc, allocation) => {
    if (!acc[allocation.productCode]) {
      acc[allocation.productCode] = [];
    }
    acc[allocation.productCode].push(allocation);
    return acc;
  }, {} as Record<string, typeof packageAllocations>);

  return (
    <Card className="border-success border-2 shadow-lg">
      <Card.Header className="bg-success text-white py-3">
        <h4 className="mb-0 text-center">
          <i className="bi bi-box-seam me-2"></i>
          Optimal Packaging Solution
        </h4>
      </Card.Header>
      <Card.Body>
      
      <div className="mt-3">
        {Object.entries(groupedPackages).map(([productCode, allocations]) => (
          <Card key={productCode} className="mb-4 border-start border-4 border-start-info">
            <Card.Body>
              <h5 className="card-title mb-4">
                <Badge bg="info" className="me-2">Product</Badge>
                {productCode}
              </h5>
            
            <Row className="g-3">
              {allocations.map((allocation, index) => (
                <Col md={4} key={index}>
                  <Card className="text-center border-primary border-2 h-100">
                    <Card.Body className="d-flex flex-column justify-content-center align-items-center py-4">
                      <div className="display-4 fw-bold text-primary mb-2">
                        {allocation.count}
                      </div>
                      <div className="text-muted mb-2">
                        <i className="bi bi-box me-1"></i>
                        {allocation.packageSize}-pack
                      </div>
                      <div className="fw-bold text-success fs-5">
                        ${(allocation.packagePrice * allocation.count).toFixed(2)}
                      </div>
                    </Card.Body>
                  </Card>
                </Col>
              ))}
            </Row>
            </Card.Body>
          </Card>
        ))}
        
        <Card className="border-dark border-2 bg-dark text-white mt-4">
          <Card.Body>
            <div className="d-flex justify-content-between align-items-center">
              <h5 className="mb-0 fw-bold">TOTAL AMOUNT:</h5>
              <h3 className="mb-0 fw-bold text-success">
                ${totalAmount.toFixed(2)}
              </h3>
            </div>
          </Card.Body>
        </Card>
      </div>
    </Card.Body>
  </Card>
  );
}
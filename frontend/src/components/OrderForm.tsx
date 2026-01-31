import { useState } from 'react';
import { useProducts, useCreateOrder } from '../hooks/useOrder';
import type { OrderItem } from '../services/api';
import PackageResult from './PackageResult';
import { Form, Button, Card, Alert, Spinner, Row, Col } from 'react-bootstrap';

export default function OrderForm() {
  const [orderItems, setOrderItems] = useState<OrderItem[]>([
    { productCode: '', quantity: 1, unitPrice: 0 }
  ]);
  
  const { data: products, isLoading: productsLoading, error: productsError } = useProducts();
  const createOrderMutation = useCreateOrder();

  const handleAddItem = () => {
    setOrderItems([...orderItems, { productCode: '', quantity: 1, unitPrice: 0 }]);
  };

  const handleRemoveItem = (index: number) => {
    if (orderItems.length > 1) {
      const newItems = [...orderItems];
      newItems.splice(index, 1);
      setOrderItems(newItems);
    }
  };

  const handleItemChange = (index: number, field: keyof OrderItem, value: string | number) => {
    const newItems = [...orderItems];
    newItems[index] = { ...newItems[index], [field]: value };
    
    // Auto-set unit price
    if (field === 'productCode' && products) {
      const product = products.find(p => p.code === value);
      if (product && product.packages.length > 0) {
        // Use price of smallest package as unit price
        const minPackage = product.packages.reduce((min, pkg) => 
          pkg.size < min.size ? pkg : min
        );
        newItems[index].unitPrice = minPackage.price / minPackage.size;
      }
    }
    
    setOrderItems(newItems);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    // Filter out invalid order items
    const validItems = orderItems.filter(item => 
      item.productCode && item.quantity > 0
    );

    if (validItems.length === 0) {
      alert('Please add at least one valid order item');
      return;
    }

    try {
      await createOrderMutation.mutateAsync({
        items: validItems
      });
    } catch (error) {
      console.error('Failed to create order:', error);
    }
  };

  if (productsLoading) {
    return (
      <div className="text-center py-5">
        <Spinner animation="border" variant="primary" className="mb-3" />
        <p className="text-muted">Loading product data...</p>
      </div>
    );
  }

  if (productsError) {
    return (
      <Alert variant="danger" className="text-center">
        <i className="bi bi-exclamation-triangle-fill me-2"></i>
        Failed to load product data: {productsError.message}
      </Alert>
    );
  }

  return (
    <Card className="border-0 shadow-sm mb-4">
      <Card.Body className="p-0">
        <Row className="g-0">
          {/* Left Column - Order Details */}
          <Col lg={6} className="border-end">
            <div className="scroll-container" style={{ 
              maxHeight: 'calc(100vh - 250px)', 
              overflowY: 'auto',
              padding: '1.5rem'
            }}>
              <Form id="order-form" onSubmit={handleSubmit}>
              <div className="mb-4">
                <h3 className="card-title mb-4">
                  <i className="bi bi-cart-check me-2 text-primary"></i>
                  Order Details
                </h3>
          
          {orderItems.map((item, index) => (
            <Card key={index} className="mb-3 border-start border-4 border-start-primary shadow-sm">
              <Card.Body>
                <Row className="align-items-end">
                  <Col md={4} className="mb-3">
                    <Form.Group>
                      <Form.Label className="fw-medium">
                        <i className="bi bi-box me-1"></i>
                        Product *
                      </Form.Label>
                      <Form.Select
                        value={item.productCode}
                        onChange={(e) => handleItemChange(index, 'productCode', e.target.value)}
                        required
                      >
                        <option value="">Select Product</option>
                        {products?.map(product => (
                          <option key={product.code} value={product.code}>
                            {product.name} ({product.code})
                          </option>
                        ))}
                      </Form.Select>
                    </Form.Group>
                  </Col>
                  
                  <Col md={3} className="mb-3">
                    <Form.Group>
                      <Form.Label className="fw-medium">
                        <i className="bi bi-hash me-1"></i>
                        Quantity *
                      </Form.Label>
                      <div className="input-group">
                        <Form.Control
                          type="number"
                          min="1"
                          value={item.quantity}
                          onChange={(e) => handleItemChange(index, 'quantity', parseInt(e.target.value) || 0)}
                          required
                        />
                        <button 
                          className="btn btn-outline-secondary dropdown-toggle" 
                          type="button" 
                          data-bs-toggle="dropdown" 
                          aria-expanded="false"
                        >
                          Suggested
                        </button>
                        <ul className="dropdown-menu">
                          <li><button className="dropdown-item" onClick={() => handleItemChange(index, 'quantity', 3)}>3 pcs (Economy Pack)</button></li>
                          <li><button className="dropdown-item" onClick={() => handleItemChange(index, 'quantity', 5)}>5 pcs (Recommended)</button></li>
                          <li><button className="dropdown-item" onClick={() => handleItemChange(index, 'quantity', 9)}>9 pcs (Family Pack)</button></li>
                          <li><hr className="dropdown-divider" /></li>
                          <li><button className="dropdown-item" onClick={() => handleItemChange(index, 'quantity', 10)}>10 pcs (Combo Deal)</button></li>
                          <li><button className="dropdown-item" onClick={() => handleItemChange(index, 'quantity', 15)}>15 pcs (Bulk Purchase)</button></li>
                        </ul>
                      </div>
                    </Form.Group>
                  </Col>
                  
                  <Col md={3} className="mb-3">
                    <Form.Group>
                      <Form.Label className="fw-medium">
                        <i className="bi bi-currency-dollar me-1"></i>
                        Unit Price
                      </Form.Label>
                      <Form.Control
                        type="number"
                        step="0.01"
                        min="0"
                        value={item.unitPrice}
                        readOnly
                        plaintext
                      />
                    </Form.Group>
                  </Col>
                  
                  <Col md={2} className="mb-3">
                    <Button
                      variant="outline-danger"
                      onClick={() => handleRemoveItem(index)}
                      disabled={orderItems.length <= 1}
                      className="w-100"
                    >
                      <i className="bi bi-trash"></i>
                    </Button>
                  </Col>
                </Row>
              </Card.Body>
            </Card>
          ))}
        </div>

        <div className="d-flex flex-column flex-md-row gap-3 mt-4">
          <Button
            variant="success"
            onClick={handleAddItem}
            className="flex-fill"
          >
            <i className="bi bi-plus-circle me-2"></i>
            Add Product
          </Button>
          
          <Button
            variant="primary"
            type="submit"
            disabled={createOrderMutation.isPending}
            form="order-form"
            className="flex-fill"
          >
            {createOrderMutation.isPending ? (
              <>
                <Spinner
                  as="span"
                  animation="border"
                  size="sm"
                  role="status"
                  aria-hidden="true"
                  className="me-2"
                />
                Calculating...
              </>
            ) : (
              <>
                <i className="bi bi-calculator me-2"></i>
                Calculate Optimal Packaging
              </>
            )}
          </Button>
              </div>
            </Form>
            </div>
          </Col>
          
          {/* Right Column - Optimal Packaging Solution */}
          <Col lg={6}>
            {createOrderMutation.isSuccess ? (
              <div className="scroll-container" style={{ 
                maxHeight: 'calc(100vh - 250px)', 
                overflowY: 'auto',
                padding: '1.5rem'
              }}>
                <PackageResult result={createOrderMutation.data} />
              </div>
            ) : (
              <div className="d-flex flex-column justify-content-center align-items-center h-100 text-muted" style={{ minHeight: '400px' }}>
                <i className="bi bi-box-seam display-1 mb-3"></i>
                <h5 className="mb-2">Optimal Packaging Solution</h5>
                <p className="text-center mb-0">
                  Submit your order to see the optimal packaging solution<br/>
                  and total cost calculation
                </p>
              </div>
            )}
          </Col>
        </Row>
      </Card.Body>
      
      {/* Action Buttons - Fixed at bottom */}
      <div className="border-top p-4 bg-light">
        <div className="d-flex flex-column flex-md-row gap-3">
          <Button
            variant="success"
            onClick={handleAddItem}
            className="flex-fill"
          >
            <i className="bi bi-plus-circle me-2"></i>
            Add Product
          </Button>
          
          <Button
            variant="primary"
            type="submit"
            disabled={createOrderMutation.isPending}
            form="order-form"
            className="flex-fill"
          >
            {createOrderMutation.isPending ? (
              <>
                <Spinner
                  as="span"
                  animation="border"
                  size="sm"
                  role="status"
                  aria-hidden="true"
                  className="me-2"
                />
                Calculating...
              </>
            ) : (
              <>
                <i className="bi bi-calculator me-2"></i>
                Calculate Optimal Packaging
              </>
            )}
          </Button>
        </div>
      </div>

      {createOrderMutation.isError && (
        <Alert variant="danger" className="mb-0 rounded-0">
          <i className="bi bi-exclamation-triangle-fill me-2"></i>
          Order calculation failed: {(createOrderMutation.error as Error)?.message || 'Unknown error'}
        </Alert>
      )}
    </Card>
  );
}
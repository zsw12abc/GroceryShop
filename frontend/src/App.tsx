import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';
import OrderForm from './components/OrderForm';
import 'bootstrap/dist/css/bootstrap.min.css';

// 创建QueryClient实例
const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1,
      refetchOnWindowFocus: false,
    },
  },
});

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <div className="container-fluid min-vh-100 bg-light py-4">
        <div className="row justify-content-center">
          <div className="col-xxl-8 col-xl-10 col-lg-12">
            <div className="card shadow-lg border-0 rounded-4 mb-4">
              <div className="card-header bg-primary text-white text-center py-4 rounded-top-4">
                <h1 className="display-5 fw-bold mb-2">GroceryShop</h1>
                <p className="lead mb-0">Intelligent Package Allocation System</p>
              </div>
              <div className="card-body p-4 p-md-5">
                <OrderForm />
              </div>
            </div>
            
            <footer className="text-center text-muted mt-4">
              <small>© 2026 Arik Hobbs - TianJi / TIANJI</small>
            </footer>
          </div>
        </div>
      </div>
      <ReactQueryDevtools initialIsOpen={false} />
    </QueryClientProvider>
  );
}

export default App;

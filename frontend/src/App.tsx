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
      <div className="app-container">
        <div className="d-flex flex-column min-vh-100">
          {/* Header */}
          <header className="bg-primary text-white py-4 shadow-sm">
            <div className="container-fluid">
              <div className="text-center">
                <h1 className="display-4 fw-bold mb-2">GroceryShop</h1>
                <p className="lead mb-0 opacity-75">Intelligent Package Allocation System</p>
              </div>
            </div>
          </header>
          
          {/* Main Content */}
          <main className="flex-grow-1 py-4 overflow-auto">
            <div className="container-fluid">
              <div className="row justify-content-center">
                <div className="col-xxl-10 col-xl-11 col-lg-12">
                  <div className="card shadow-lg border-0 rounded-4">
                    <div className="card-body p-4 p-md-5">
                      <OrderForm />
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </main>
          
          {/* Footer */}
          <footer className="bg-light border-top py-3">
            <div className="container-fluid">
              <div className="text-center text-muted">
                <small>© 2026 Arik Hobbs - TianJi / TIANJI</small>
              </div>
            </div>
          </footer>
        </div>
      </div>
      <ReactQueryDevtools initialIsOpen={false} />
    </QueryClientProvider>
  );
}

export default App;

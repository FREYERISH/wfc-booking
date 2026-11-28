import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import {
  Trophy,
  Calendar,
  Ticket,
  Users,
  IndianRupee,
  TrendingUp,
  LogOut,
  Menu,
  X,
  ChevronRight,
  Loader2,
} from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { cn } from '@/lib/utils';
import { format } from 'date-fns';
import { isAdminAuthenticated, adminLogout, getDashboardStats, getRecentBookings, getAllMatches } from '@/services/api';
import { DashboardStats, Booking, Match } from '@/types';
import { formatCurrency } from '@/utils/formatters';

interface StatCard {
  title: string;
  value: string | number;
  icon: React.ElementType;
  trend?: string;
  color: string;
}

const AdminDashboard = () => {
  const navigate = useNavigate();
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [stats, setStats] = useState<DashboardStats | null>(null);
  const [recentBookings, setRecentBookings] = useState<Booking[]>([]);
  const [upcomingMatches, setUpcomingMatches] = useState<Match[]>([]);

  useEffect(() => {
    if (!isAdminAuthenticated()) {
      navigate('/admin/login');
      return;
    }

    const fetchData = async () => {
      try {
        const [statsData, bookingsData, matchesData] = await Promise.all([
          getDashboardStats().catch(() => null),
          getRecentBookings(5).catch(() => []),
          getAllMatches().catch(() => []),
        ]);
        
        setStats(statsData);
        setRecentBookings(bookingsData);
        setUpcomingMatches(matchesData.filter(m => m.isActive).slice(0, 3));
      } catch (error) {
        console.error('Failed to fetch dashboard data:', error);
      } finally {
        setIsLoading(false);
      }
    };

    fetchData();
  }, [navigate]);

  const handleLogout = () => {
    adminLogout();
  };

  const statsCards: StatCard[] = [
    { title: 'Total Matches', value: stats?.totalMatches || 0, icon: Calendar, color: 'bg-primary' },
    { title: 'Total Bookings', value: stats?.totalBookings || 0, icon: Ticket, color: 'bg-accent' },
    { title: 'Revenue', value: formatCurrency(stats?.totalRevenue || 0), icon: IndianRupee, color: 'bg-success' },
    { title: 'Waiting Lists', value: stats?.activeWaitingLists || 0, icon: Users, color: 'bg-secondary' },
  ];

  const navItems = [
    { href: '/admin/dashboard', label: 'Dashboard', icon: TrendingUp, active: true },
    { href: '/admin/matches', label: 'Matches', icon: Calendar },
    { href: '#', label: 'Bookings', icon: Ticket },
    { href: '#', label: 'Waiting Lists', icon: Users },
  ];

  if (isLoading) {
    return (
      <div className="min-h-screen bg-background flex items-center justify-center">
        <Loader2 className="w-10 h-10 text-primary animate-spin" />
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-muted/30">
      {/* Mobile Sidebar Overlay */}
      {isSidebarOpen && (
        <div
          className="fixed inset-0 bg-foreground/50 z-40 lg:hidden"
          onClick={() => setIsSidebarOpen(false)}
        />
      )}

      {/* Sidebar */}
      <aside
        className={cn(
          "fixed top-0 left-0 h-full w-64 bg-card border-r border-border z-50 transition-transform duration-300",
          "lg:translate-x-0",
          isSidebarOpen ? "translate-x-0" : "-translate-x-full"
        )}
      >
        <div className="flex flex-col h-full">
          {/* Logo */}
          <div className="p-6 border-b border-border">
            <div className="flex items-center gap-3">
              <div className="w-10 h-10 rounded-xl bg-primary flex items-center justify-center">
                <Trophy className="w-5 h-5 text-primary-foreground" />
              </div>
              <div>
                <span className="font-bold text-foreground">WFC Admin</span>
                <p className="text-xs text-muted-foreground">Management Portal</p>
              </div>
            </div>
          </div>

          {/* Navigation */}
          <nav className="flex-1 p-4 space-y-1">
            {navItems.map((item) => (
              <Link
                key={item.label}
                to={item.href}
                className={cn(
                  "flex items-center gap-3 px-4 py-3 rounded-lg text-sm font-medium transition-all",
                  item.active
                    ? "bg-primary/10 text-primary"
                    : "text-muted-foreground hover:text-foreground hover:bg-muted"
                )}
              >
                <item.icon className="w-5 h-5" />
                {item.label}
              </Link>
            ))}
          </nav>

          {/* Logout */}
          <div className="p-4 border-t border-border">
            <Button variant="ghost" className="w-full justify-start gap-3" onClick={handleLogout}>
              <LogOut className="w-5 h-5" />
              Logout
            </Button>
          </div>
        </div>
      </aside>

      {/* Main Content */}
      <div className="lg:ml-64">
        {/* Top Bar */}
        <header className="sticky top-0 z-30 bg-card/80 backdrop-blur-xl border-b border-border">
          <div className="flex items-center justify-between px-4 lg:px-8 h-16">
            <button
              className="lg:hidden p-2 rounded-lg hover:bg-muted"
              onClick={() => setIsSidebarOpen(!isSidebarOpen)}
            >
              {isSidebarOpen ? <X className="w-5 h-5" /> : <Menu className="w-5 h-5" />}
            </button>
            <h1 className="text-xl font-semibold text-foreground">Dashboard</h1>
            <div className="flex items-center gap-2">
              <span className="text-sm text-muted-foreground hidden sm:inline">Welcome, Admin</span>
              <div className="w-8 h-8 rounded-full bg-primary/10 flex items-center justify-center">
                <span className="text-sm font-semibold text-primary">A</span>
              </div>
            </div>
          </div>
        </header>

        {/* Content */}
        <main className="p-4 lg:p-8">
          {/* Stats Grid */}
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
            {statsCards.map((stat, index) => (
              <div
                key={stat.title}
                className="glass-card p-6 opacity-0 animate-fade-in"
                style={{ animationDelay: `${index * 100}ms`, animationFillMode: 'forwards' }}
              >
                <div className="flex items-start justify-between">
                  <div>
                    <p className="text-sm text-muted-foreground mb-1">{stat.title}</p>
                    <p className="text-2xl font-bold text-foreground">{stat.value}</p>
                    {stat.trend && (
                      <p className="text-xs text-primary mt-1">{stat.trend}</p>
                    )}
                  </div>
                  <div className={cn("w-12 h-12 rounded-xl flex items-center justify-center", stat.color)}>
                    <stat.icon className="w-6 h-6 text-primary-foreground" />
                  </div>
                </div>
              </div>
            ))}
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
            {/* Recent Bookings */}
            <div className="glass-card p-6 animate-fade-in" style={{ animationDelay: '400ms' }}>
              <div className="flex items-center justify-between mb-6">
                <h2 className="text-lg font-semibold text-foreground">Recent Bookings</h2>
                <Button variant="ghost" size="sm" className="gap-1">
                  View All <ChevronRight className="w-4 h-4" />
                </Button>
              </div>
              <div className="space-y-4">
                {recentBookings.length === 0 ? (
                  <p className="text-sm text-muted-foreground text-center py-4">No recent bookings</p>
                ) : (
                  recentBookings.map((booking) => (
                    <div key={booking.bookingId} className="flex items-center justify-between p-3 rounded-lg bg-muted/50">
                      <div className="flex items-center gap-3">
                        <div className="w-10 h-10 rounded-full bg-primary/10 flex items-center justify-center">
                          <span className="text-sm font-semibold text-primary">
                            {booking.playerName.charAt(0)}
                          </span>
                        </div>
                        <div>
                          <p className="font-medium text-foreground text-sm">{booking.playerName}</p>
                          <p className="text-xs text-muted-foreground">{booking.match?.location || 'Match'}</p>
                        </div>
                      </div>
                      <div className="text-right">
                        <p className="font-semibold text-foreground">{formatCurrency(booking.totalAmount)}</p>
                        <Badge variant={booking.bookingStatus === 'Confirmed' ? 'success' : 'pending'} className="text-xs">
                          {booking.bookingStatus}
                        </Badge>
                      </div>
                    </div>
                  ))
                )}
              </div>
            </div>

            {/* Upcoming Matches */}
            <div className="glass-card p-6 animate-fade-in" style={{ animationDelay: '500ms' }}>
              <div className="flex items-center justify-between mb-6">
                <h2 className="text-lg font-semibold text-foreground">Upcoming Matches</h2>
                <Link to="/admin/matches">
                  <Button variant="ghost" size="sm" className="gap-1">
                    Manage <ChevronRight className="w-4 h-4" />
                  </Button>
                </Link>
              </div>
              <div className="space-y-4">
                {upcomingMatches.length === 0 ? (
                  <p className="text-sm text-muted-foreground text-center py-4">No upcoming matches</p>
                ) : (
                  upcomingMatches.map((match) => {
                    const isFull = match.availableSlots === 0;
                    return (
                      <div key={match.matchId} className="flex items-center justify-between p-3 rounded-lg bg-muted/50">
                        <div className="flex items-center gap-3">
                          <div className="w-12 h-12 rounded-lg bg-primary/10 flex flex-col items-center justify-center">
                            <span className="text-xs font-semibold text-primary">
                              {format(new Date(match.matchDate), 'MMM')}
                            </span>
                            <span className="text-lg font-bold text-primary leading-none">
                              {format(new Date(match.matchDate), 'd')}
                            </span>
                          </div>
                          <div>
                            <p className="font-medium text-foreground text-sm">{match.location}</p>
                            <p className="text-xs text-muted-foreground">
                              {format(new Date(match.matchDate), 'EEEE, h:mm a')}
                            </p>
                          </div>
                        </div>
                        <Badge variant={isFull ? 'destructive' : 'secondary'}>
                          {match.totalSlots - match.availableSlots}/{match.totalSlots}
                        </Badge>
                      </div>
                    );
                  })
                )}
              </div>
            </div>
          </div>

          {/* Quick Actions */}
          <div className="mt-8 glass-card p-6 animate-fade-in" style={{ animationDelay: '600ms' }}>
            <h2 className="text-lg font-semibold text-foreground mb-4">Quick Actions</h2>
            <div className="flex flex-wrap gap-3">
              <Link to="/admin/matches">
                <Button className="gap-2">
                  <Calendar className="w-4 h-4" />
                  Create New Match
                </Button>
              </Link>
              <Button variant="outline" className="gap-2">
                <Ticket className="w-4 h-4" />
                Export Bookings
              </Button>
              <Button variant="outline" className="gap-2">
                <Users className="w-4 h-4" />
                View Waiting Lists
              </Button>
            </div>
          </div>
        </main>
      </div>
    </div>
  );
};

export default AdminDashboard;

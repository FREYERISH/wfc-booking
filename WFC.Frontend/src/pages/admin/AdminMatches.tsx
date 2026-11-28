import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import {
  Trophy,
  Calendar,
  Ticket,
  Users,
  TrendingUp,
  LogOut,
  Menu,
  X,
  Plus,
  Edit,
  Trash2,
  Copy,
  Eye,
  Loader2,
  MapPin,
  IndianRupee,
} from 'lucide-react';
import { format } from 'date-fns';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Textarea } from '@/components/ui/textarea';
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from '@/components/ui/dialog';
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from '@/components/ui/alert-dialog';
import { useToast } from '@/hooks/use-toast';
import { cn } from '@/lib/utils';
import { Match } from '@/types';
import {
  getAllMatches,
  createMatch,
  updateMatch,
  deleteMatch,
} from '@/services/api';



const AdminMatches = () => {
  const navigate = useNavigate();
  const { toast } = useToast();
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [matches, setMatches] = useState<Match[]>([]);
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [editingMatch, setEditingMatch] = useState<Match | null>(null);
  const [filter, setFilter] = useState<'all' | 'upcoming' | 'past' | 'inactive'>('all');
  const [previewMatch, setPreviewMatch] = useState<Match | null>(null);
  const [isPreviewOpen, setIsPreviewOpen] = useState(false);


  // Form state
  const [formData, setFormData] = useState({
    matchDate: '',
    location: '',
    totalSlots: 14,
    pricePerSlot: 250,
    description: '',
  });

  useEffect(() => {
    const token = localStorage.getItem('adminToken');

    if (!token) {
      navigate('/admin/login');
      return;
    }

    const loadMatches = async () => {
      try {
        setIsLoading(true);

        const data = await getAllMatches();
        setMatches(data || []);
      } catch (error) {
        console.error('Error loading matches:', error);

        toast({
          title: 'Error',
          description: 'Unable to load matches from database.',
          variant: 'destructive',
        });
      } finally {
        setIsLoading(false);
      }
    };

    loadMatches();
  }, [navigate]);

  const handleLogout = () => {
    localStorage.removeItem('adminToken');
    navigate('/admin/login');
  };

  const handleCopyLink = (matchId: number) => {
    const link = `${window.location.origin}/match/${matchId}`;
    navigator.clipboard.writeText(link);
    toast({ title: 'Link Copied!', description: 'Booking link copied to clipboard.' });
  };

  const handleDelete = async (matchId: number) => {
  try {
    await deleteMatch(matchId);

    // Refresh matches from database
    const data = await getAllMatches();
    setMatches(data || []);

    toast({
      title: 'Match Deleted',
      description: 'Match deleted successfully.',
    });
  } catch (error: any) {
    console.error('Error deleting match:', error);

    toast({
      title: 'Delete Failed',
      description:
        error.response?.data?.message ||
        error.message ||
        'Unable to delete match.',
      variant: 'destructive',
    });
  }
};

  const handleSaveMatch = async () => {
  try {
    if (!formData.matchDate || !formData.location) {
      toast({
        title: 'Validation Error',
        description: 'Please enter match date and location.',
        variant: 'destructive',
      });
      return;
    }

    const payload = {
      matchDate: formData.matchDate,
      location: formData.location,
      totalSlots: formData.totalSlots,
      pricePerSlot: formData.pricePerSlot,
      description: formData.description,
    };

    if (editingMatch) {
      const updatedMatch = await updateMatch(
        editingMatch.matchId,
        payload
      );

      setMatches(prev =>
        prev.map(m =>
          m.matchId === editingMatch.matchId
            ? updatedMatch
            : m
        )
      );

      toast({
        title: 'Match Updated',
        description: 'Match updated successfully.',
      });
    } else {
      const createdMatch = await createMatch(payload);

      setMatches(prev => [...prev, createdMatch]);

      toast({
        title: 'Match Created',
        description: 'Match saved successfully to database.',
      });
    }

    setIsDialogOpen(false);
    resetForm();

  } catch (error: any) {
    console.error('Error saving match:', error);

    toast({
      title: 'Save Failed',
      description:
        error.response?.data?.message ||
        error.message ||
        'Unable to save match.',
      variant: 'destructive',
    });
  }
};

  const resetForm = () => {
    setFormData({ matchDate: '', location: '', totalSlots: 14, pricePerSlot: 250, description: '' });
    setEditingMatch(null);
  };

  const openEditDialog = (match: Match) => {
    setEditingMatch(match);
    setFormData({
      matchDate: format(new Date(match.matchDate), "yyyy-MM-dd'T'HH:mm"),
      location: match.location,
      totalSlots: match.totalSlots,
      pricePerSlot: match.pricePerSlot,
      description: match.description,
    });
    setIsDialogOpen(true);
  };

  const openPreviewDialog = (match: Match) => {
  setPreviewMatch(match);
  setIsPreviewOpen(true);
  };


  const filteredMatches = matches.filter((match) => {
    const isUpcoming = new Date(match.matchDate) > new Date();

    if (filter === 'upcoming') return isUpcoming && match.isActive;
    if (filter === 'past') return !isUpcoming;
    if (filter === 'inactive') return !match.isActive;

    return true;
  });

  const navItems = [
    { href: '/admin/dashboard', label: 'Dashboard', icon: TrendingUp },
    { href: '/admin/matches', label: 'Matches', icon: Calendar, active: true },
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
      {isSidebarOpen && (
        <div className="fixed inset-0 bg-foreground/50 z-40 lg:hidden" onClick={() => setIsSidebarOpen(false)} />
      )}

      {/* Sidebar */}
      <aside className={cn(
        "fixed top-0 left-0 h-full w-64 bg-card border-r border-border z-50 transition-transform duration-300 lg:translate-x-0",
        isSidebarOpen ? "translate-x-0" : "-translate-x-full"
      )}>
        <div className="flex flex-col h-full">
          <div className="p-6 border-b border-border">
            <Link to="/admin/dashboard" className="flex items-center gap-3">
              <div className="w-10 h-10 rounded-xl bg-primary flex items-center justify-center">
                <Trophy className="w-5 h-5 text-primary-foreground" />
              </div>
              <span className="font-bold text-foreground">WFC Admin</span>
            </Link>
          </div>
          <nav className="flex-1 p-4 space-y-1">
            {navItems.map((item) => (
              <Link
                key={item.label}
                to={item.href}
                className={cn(
                  "flex items-center gap-3 px-4 py-3 rounded-lg text-sm font-medium transition-all",
                  item.active ? "bg-primary/10 text-primary" : "text-muted-foreground hover:text-foreground hover:bg-muted"
                )}
              >
                <item.icon className="w-5 h-5" />
                {item.label}
              </Link>
            ))}
          </nav>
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
        <header className="sticky top-0 z-30 bg-card/80 backdrop-blur-xl border-b border-border">
          <div className="flex items-center justify-between px-4 lg:px-8 h-16">
            <button className="lg:hidden p-2 rounded-lg hover:bg-muted" onClick={() => setIsSidebarOpen(!isSidebarOpen)}>
              {isSidebarOpen ? <X className="w-5 h-5" /> : <Menu className="w-5 h-5" />}
            </button>
            <h1 className="text-xl font-semibold text-foreground">Matches</h1>
            <Dialog open={isDialogOpen} onOpenChange={(open) => { setIsDialogOpen(open); if (!open) resetForm(); }}>
              <DialogTrigger asChild>
                <Button className="gap-2">
                  <Plus className="w-4 h-4" />
                  <span className="hidden sm:inline">Create Match</span>
                </Button>
              </DialogTrigger>
              <DialogContent className="max-w-md">
                <DialogHeader>
                  <DialogTitle>{editingMatch ? 'Edit Match' : 'Create New Match'}</DialogTitle>
                </DialogHeader>
                <div className="space-y-4 mt-4">
                  <div className="space-y-2">
                    <Label>Date & Time</Label>
                    <Input
                      type="datetime-local"
                      value={formData.matchDate}
                      onChange={(e) => setFormData({ ...formData, matchDate: e.target.value })}
                    />
                  </div>
                  <div className="space-y-2">
                    <Label>Location</Label>
                    <Input
                      placeholder="Enter venue"
                      value={formData.location}
                      onChange={(e) => setFormData({ ...formData, location: e.target.value })}
                    />
                  </div>
                  <div className="grid grid-cols-2 gap-4">
                    <div className="space-y-2">
                      <Label>Total Slots</Label>
                      <Input
                        type="number"
                        value={formData.totalSlots}
                        onChange={(e) => setFormData({ ...formData, totalSlots: parseInt(e.target.value) })}
                      />
                    </div>
                    <div className="space-y-2">
                      <Label>Price per Slot (₹)</Label>
                      <Input
                        type="number"
                        value={formData.pricePerSlot}
                        onChange={(e) => setFormData({ ...formData, pricePerSlot: parseInt(e.target.value) })}
                      />
                    </div>
                  </div>
                  <div className="space-y-2">
                    <Label>Description</Label>
                    <Textarea
                      placeholder="Match description..."
                      value={formData.description}
                      onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                    />
                  </div>
                  <div className="flex gap-3 pt-4">
                    <Button variant="outline" className="flex-1" onClick={() => { setIsDialogOpen(false); resetForm(); }}>
                      Cancel
                    </Button>
                    <Button className="flex-1" onClick={handleSaveMatch}>
                      {editingMatch ? 'Save Changes' : 'Create Match'}
                    </Button>
                  </div>
                </div>
              </DialogContent>
            </Dialog>
          </div>
        </header>

        <main className="p-4 lg:p-8">
          {/* Filters */}
          <div className="flex gap-2 mb-6 flex-wrap">
            {(['all', 'upcoming', 'past', 'inactive'] as const).map((f) => (
              <Button
                key={f}
                variant={filter === f ? 'default' : 'outline'}
                size="sm"
                onClick={() => setFilter(f)}
                className="capitalize"
              >
                {f}
              </Button>
            ))}
          </div>

          {/* Matches Grid */}
          <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-6">
            {filteredMatches.map((match, index) => {
              const isUpcoming = new Date(match.matchDate) > new Date();
              return (
                <div
                  key={match.matchId}
                  className="glass-card overflow-hidden opacity-0 animate-fade-in"
                  style={{ animationDelay: `${index * 50}ms`, animationFillMode: 'forwards' }}
                >
                  <div className={cn("h-1.5 w-full", isUpcoming ? "bg-primary" : "bg-muted-foreground")} />
                  <div className="p-5 space-y-4">
                    <div className="flex items-start justify-between">
                      <div>
                        <div className="flex items-center gap-2 text-primary font-semibold">
                          <Calendar className="w-4 h-4" />
                          {format(new Date(match.matchDate), 'EEE, MMM d')}
                        </div>
                        <p className="text-sm text-muted-foreground">
                          {format(new Date(match.matchDate), 'h:mm a')}
                        </p>
                      </div>
                      <Badge variant={match.isActive ? (isUpcoming ? 'success' : 'secondary') : 'destructive'}>
                        {match.isActive ? (isUpcoming ? 'Active' : 'Completed') : 'Inactive'}
                      </Badge>
                    </div>

                    <div className="flex items-center gap-2 text-foreground">
                      <MapPin className="w-4 h-4 text-muted-foreground" />
                      <span className="text-sm">{match.location}</span>
                    </div>

                    <div className="flex items-center justify-between text-sm">
                      <div className="flex items-center gap-4">
                        <div className="flex items-center gap-1">
                          <Users className="w-4 h-4 text-muted-foreground" />
                          <span>{match.totalSlots - match.availableSlots}/{match.totalSlots}</span>
                        </div>
                        <div className="flex items-center gap-1">
                          <IndianRupee className="w-4 h-4 text-primary" />
                          <span className="font-semibold">{match.pricePerSlot}</span>
                        </div>
                      </div>
                    </div>

                    {/* Actions */}
                    <div className="flex gap-2 pt-3 border-t border-border">
                      <Button variant="outline" size="sm" className="flex-1 gap-1" onClick={() => handleCopyLink(match.matchId)}>
                        <Copy className="w-3 h-3" />
                        Copy
                      </Button>
                      <Button variant="outline" size="sm" onClick={() => openEditDialog(match)}>
                        <Edit className="w-3 h-3" />
                      </Button>
                      <Button variant="outline" size="sm" onClick={() => openPreviewDialog(match)}>
                        <Eye className="w-3 h-3" />
                      </Button>
                      <AlertDialog>
                        <AlertDialogTrigger asChild>
                          <Button variant="outline" size="sm" className="text-destructive hover:text-destructive">
                            <Trash2 className="w-3 h-3" />
                          </Button>
                        </AlertDialogTrigger>
                        <AlertDialogContent>
                          <AlertDialogHeader>
                            <AlertDialogTitle>Delete Match?</AlertDialogTitle>
                            <AlertDialogDescription>
                              This will deactivate the match. Matches with confirmed bookings
                              cannot be deleted. The match history will be preserved.
                            </AlertDialogDescription>
                          </AlertDialogHeader>
                          <AlertDialogFooter>
                            <AlertDialogCancel>Cancel</AlertDialogCancel>
                            <AlertDialogAction
                              onClick={() => handleDelete(match.matchId)}
                              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
                            >
                              Delete
                            </AlertDialogAction>
                          </AlertDialogFooter>
                        </AlertDialogContent>
                      </AlertDialog>
                    </div>
                  </div>
                </div>
              );
            })}
          </div>

          {filteredMatches.length === 0 && (
            <div className="text-center py-20">
              <Calendar className="w-16 h-16 mx-auto mb-4 text-muted-foreground/30" />
              <h3 className="text-xl font-semibold text-foreground mb-2">No Matches Found</h3>
              <p className="text-muted-foreground">Try changing the filter or create a new match.</p>
            </div>
          )}
        </main>
      </div>
    </div>
  );
};

export default AdminMatches;

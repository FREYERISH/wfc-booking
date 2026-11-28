// src/pages/MyBookings.tsx
// COMPLETE FILE - Replace your entire MyBookings.tsx with this

import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Search, Ticket, Calendar, MapPin, Users, IndianRupee, Loader2, Mail, XCircle } from 'lucide-react';
import { format } from 'date-fns';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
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
import Navbar from '@/components/layout/Navbar';
import Footer from '@/components/layout/Footer';
import { Booking } from '@/types';
import { useToast } from '@/hooks/use-toast';
import { cn } from '@/lib/utils';
import { getMyBookings, cancelBooking } from '@/services/api';

const emailSchema = z.object({
  email: z.string().email('Please enter a valid email address'),
});

type EmailFormData = z.infer<typeof emailSchema>;

const MyBookings = () => {
  const { toast } = useToast();
  const [bookings, setBookings] = useState<Booking[]>([]);
  const [isSearching, setIsSearching] = useState(false);
  const [hasSearched, setHasSearched] = useState(false);
  const [searchedEmail, setSearchedEmail] = useState('');

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<EmailFormData>({
    resolver: zodResolver(emailSchema),
  });

  const onSearch = async (data: EmailFormData) => {
    setIsSearching(true);
    setSearchedEmail(data.email);
    
    try {
      const fetchedBookings = await getMyBookings(data.email);
      setBookings(fetchedBookings);
      setHasSearched(true);
    } catch (error) {
      console.error('Failed to fetch bookings:', error);
      setBookings([]);
      setHasSearched(true);
      toast({
        title: 'Error',
        description: 'Failed to load bookings. Please try again.',
        variant: 'destructive',
      });
    } finally {
      setIsSearching(false);
    }
  };

  const handleCancelBooking = async (bookingId: number) => {
    try {
      await cancelBooking(bookingId, searchedEmail, 'User requested cancellation');
      setBookings(bookings.filter((b) => b.bookingId !== bookingId));
      toast({
        title: 'Booking Cancelled',
        description: 'Your booking has been cancelled and refund initiated.',
      });
    } catch (error) {
      console.error('Failed to cancel booking:', error);
      toast({
        title: 'Error',
        description: 'Failed to cancel booking. Please try again.',
        variant: 'destructive',
      });
    }
  };

  const getStatusBadge = (status: string) => {
    switch (status.toLowerCase()) {
      case 'confirmed':
        return <Badge variant="success">{status}</Badge>;
      case 'completed':
        return <Badge variant="secondary">{status}</Badge>;
      case 'cancelled':
        return <Badge variant="destructive">{status}</Badge>;
      default:
        return <Badge variant="pending">{status}</Badge>;
    }
  };

  const isUpcoming = (matchDate: string) => new Date(matchDate) > new Date();

  return (
    <div className="min-h-screen bg-background">
      <Navbar />

      <main className="pt-24 pb-16">
        <div className="container mx-auto px-4">
          <div className="max-w-3xl mx-auto">
            {/* Header */}
            <div className="text-center mb-8">
              <div className="w-16 h-16 mx-auto mb-4 rounded-2xl bg-primary/10 flex items-center justify-center">
                <Ticket className="w-8 h-8 text-primary" />
              </div>
              <h1 className="text-3xl font-bold text-foreground mb-2">My Bookings</h1>
              <p className="text-muted-foreground">
                Enter your email to view your booking history
              </p>
            </div>

            {/* Search Form */}
            <form onSubmit={handleSubmit(onSearch)} className="mb-8">
              <div className="glass-card p-6">
                <div className="flex flex-col sm:flex-row gap-4">
                  <div className="flex-1">
                    <div className="relative">
                      <Mail className="absolute left-3 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground" />
                      <Input
                        type="email"
                        placeholder="Enter your email address"
                        className={cn(
                          "pl-10",
                          errors.email && "border-destructive"
                        )}
                        {...register('email')}
                      />
                    </div>
                    {errors.email && (
                      <p className="text-xs text-destructive mt-1">{errors.email.message}</p>
                    )}
                  </div>
                  <Button type="submit" disabled={isSearching} className="gap-2">
                    {isSearching ? (
                      <Loader2 className="w-4 h-4 animate-spin" />
                    ) : (
                      <Search className="w-4 h-4" />
                    )}
                    View Bookings
                  </Button>
                </div>
              </div>
            </form>

            {/* Results */}
            {hasSearched && (
              <div className="space-y-4 animate-fade-in">
                {bookings.length === 0 ? (
                  <div className="glass-card p-12 text-center">
                    <Ticket className="w-16 h-16 mx-auto mb-4 text-muted-foreground/30" />
                    <h3 className="text-xl font-semibold text-foreground mb-2">No Bookings Found</h3>
                    <p className="text-muted-foreground">
                      No bookings found for {searchedEmail}
                    </p>
                  </div>
                ) : (
                  <>
                    <div className="flex items-center justify-between">
                      <h2 className="text-lg font-semibold text-foreground">
                        Found {bookings.length} booking{bookings.length !== 1 ? 's' : ''}
                      </h2>
                    </div>

                    {bookings.map((booking, index) => (
                      <div
                        key={booking.bookingId}
                        className={cn(
                          "glass-card overflow-hidden opacity-0 animate-slide-up"
                        )}
                        style={{ animationDelay: `${index * 100}ms`, animationFillMode: 'forwards' }}
                      >
                        {/* Status bar */}
                        <div className={cn(
                          "h-1 w-full",
                          booking.bookingStatus.toLowerCase() === 'confirmed' && "bg-primary",
                          booking.bookingStatus.toLowerCase() === 'completed' && "bg-secondary",
                          booking.bookingStatus.toLowerCase() === 'cancelled' && "bg-destructive"
                        )} />

                        <div className="p-6">
                          <div className="flex items-start justify-between mb-4">
                            <div>
                              <p className="text-sm text-muted-foreground">Booking ID</p>
                              <p className="font-bold text-foreground">#{booking.bookingId}</p>
                            </div>
                            <div className="flex gap-2">
                              {getStatusBadge(booking.bookingStatus)}
                              {isUpcoming(booking.match?.matchDate || '') && (
                                <Badge variant="warning">Upcoming</Badge>
                              )}
                            </div>
                          </div>

                          {booking.match && (
                            <div className="space-y-3 mb-4">
                              <div className="flex items-center gap-2 text-foreground">
                                <Calendar className="w-4 h-4 text-primary" />
                                <span className="font-medium">
                                  {format(new Date(booking.match.matchDate), 'EEE, MMM d, yyyy')} at {format(new Date(booking.match.matchDate), 'h:mm a')}
                                </span>
                              </div>
                              <div className="flex items-center gap-2 text-muted-foreground">
                                <MapPin className="w-4 h-4" />
                                <span>{booking.match.location}</span>
                              </div>
                            </div>
                          )}

                          <div className="flex items-center justify-between pt-4 border-t border-border">
                            <div className="flex items-center gap-4">
                              <div className="flex items-center gap-1">
                                <Users className="w-4 h-4 text-muted-foreground" />
                                <span className="text-sm text-muted-foreground">
                                  {booking.numberOfPlayers} player{booking.numberOfPlayers !== 1 ? 's' : ''}
                                </span>
                              </div>
                              <div className="flex items-center gap-1">
                                <IndianRupee className="w-4 h-4 text-primary" />
                                <span className="font-semibold text-foreground">{booking.totalAmount}</span>
                              </div>
                            </div>

                            {booking.bookingStatus.toLowerCase() === 'confirmed' && isUpcoming(booking.match?.matchDate || '') && (
                              <AlertDialog>
                                <AlertDialogTrigger asChild>
                                  <Button variant="destructive" size="sm" className="gap-2">
                                    <XCircle className="w-4 h-4" />
                                    Cancel
                                  </Button>
                                </AlertDialogTrigger>
                                <AlertDialogContent>
                                  <AlertDialogHeader>
                                    <AlertDialogTitle>Cancel Booking?</AlertDialogTitle>
                                    <AlertDialogDescription>
                                      Are you sure you want to cancel this booking? This action cannot be undone and refunds may take 5-7 business days.
                                    </AlertDialogDescription>
                                  </AlertDialogHeader>
                                  <AlertDialogFooter>
                                    <AlertDialogCancel>Keep Booking</AlertDialogCancel>
                                    <AlertDialogAction
                                      onClick={() => handleCancelBooking(booking.bookingId)}
                                      className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
                                    >
                                      Yes, Cancel
                                    </AlertDialogAction>
                                  </AlertDialogFooter>
                                </AlertDialogContent>
                              </AlertDialog>
                            )}
                          </div>
                        </div>
                      </div>
                    ))}
                  </>
                )}
              </div>
            )}
          </div>
        </div>
      </main>

      <Footer />
    </div>
  );
};

export default MyBookings;
import { useParams, Link } from 'react-router-dom';
import { useEffect, useState } from 'react';
import { CheckCircle2, Calendar, MapPin, Users, IndianRupee, Download, ArrowRight, Ticket, Loader2 } from 'lucide-react';
import { format } from 'date-fns';
import { Button } from '@/components/ui/button';
import Navbar from '@/components/layout/Navbar';
import Footer from '@/components/layout/Footer';
import { getBookingById } from '@/services/api';
import { Booking } from '@/types';

const BookingSuccess = () => {
  const { bookingId } = useParams<{ bookingId: string }>();
  const [booking, setBooking] = useState<Booking | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);

  useEffect(() => {
    const id = parseInt(bookingId || '0');
    if (!id) {
      setError(true);
      setLoading(false);
      return;
    }
    getBookingById(id)
      .then((data) => setBooking(data))
      .catch(() => setError(true))
      .finally(() => setLoading(false));
  }, [bookingId]);

  if (loading) {
    return (
      <div className="min-h-screen bg-background">
        <Navbar />
        <main className="pt-24 pb-16">
          <div className="container mx-auto px-4 flex flex-col items-center justify-center py-24">
            <Loader2 className="w-10 h-10 text-primary animate-spin mb-4" />
            <p className="text-muted-foreground">Loading your booking…</p>
          </div>
        </main>
        <Footer />
      </div>
    );
  }

  if (error || !booking) {
    return (
      <div className="min-h-screen bg-background">
        <Navbar />
        <main className="pt-24 pb-16">
          <div className="container mx-auto px-4 max-w-2xl text-center py-16">
            <h1 className="text-2xl font-bold text-foreground mb-2">Booking not found</h1>
            <p className="text-muted-foreground mb-6">
              We couldn't load this booking. Please check "My Bookings".
            </p>
            <Link to="/my-bookings">
              <Button variant="hero" size="lg" className="gap-2">
                <Ticket className="w-4 h-4" />
                View My Bookings
              </Button>
            </Link>
          </div>
        </main>
        <Footer />
      </div>
    );
  }

  const matchDate = booking.match?.matchDate;
  const location = booking.match?.location;

  return (
    <div className="min-h-screen bg-background">
      <Navbar />

      <main className="pt-24 pb-16">
        <div className="container mx-auto px-4">
          <div className="max-w-2xl mx-auto">
            {/* Success Animation */}
            <div className="text-center mb-8 animate-bounce-in">
              <div className="w-24 h-24 mx-auto mb-6 rounded-full bg-primary/10 flex items-center justify-center">
                <CheckCircle2 className="w-14 h-14 text-primary" />
              </div>
              <h1 className="text-3xl lg:text-4xl font-bold text-foreground mb-2">
                Booking Confirmed!
              </h1>
              <p className="text-muted-foreground">
                Your slot has been successfully booked. See you on the field!
              </p>
            </div>

            {/* Booking Details Card */}
            <div className="glass-card overflow-hidden animate-fade-in" style={{ animationDelay: '300ms' }}>
              {/* Green header */}
              <div className="bg-primary p-4 text-primary-foreground">
                <div className="flex items-center justify-between">
                  <span className="text-sm font-medium opacity-90">Booking ID</span>
                  <span className="font-bold">#{booking.bookingId}</span>
                </div>
              </div>

              <div className="p-6 space-y-6">
                {/* Match Details */}
                <div className="space-y-4">
                  <h3 className="text-sm font-semibold text-muted-foreground uppercase tracking-wide">
                    Match Details
                  </h3>
                  
                  {matchDate && (
                    <div className="flex items-center gap-3">
                      <div className="w-10 h-10 rounded-lg bg-primary/10 flex items-center justify-center">
                        <Calendar className="w-5 h-5 text-primary" />
                      </div>
                      <div>
                        <p className="font-medium text-foreground">
                          {format(new Date(matchDate), 'EEEE, MMMM d, yyyy')}
                        </p>
                        <p className="text-sm text-muted-foreground">
                          {format(new Date(matchDate), 'h:mm a')}
                        </p>
                      </div>
                    </div>
                  )}

                  {location && (
                    <div className="flex items-center gap-3">
                      <div className="w-10 h-10 rounded-lg bg-primary/10 flex items-center justify-center">
                        <MapPin className="w-5 h-5 text-primary" />
                      </div>
                      <p className="font-medium text-foreground">{location}</p>
                    </div>
                  )}
                </div>

                {/* Divider */}
                <div className="border-t border-border" />

                {/* Player Details */}
                <div className="space-y-4">
                  <h3 className="text-sm font-semibold text-muted-foreground uppercase tracking-wide">
                    Booking Details
                  </h3>
                  
                  <div className="grid grid-cols-2 gap-4">
                    <div>
                      <p className="text-sm text-muted-foreground">Player Name</p>
                      <p className="font-medium text-foreground">{booking.playerName}</p>
                    </div>
                    <div>
                      <p className="text-sm text-muted-foreground">Email</p>
                      <p className="font-medium text-foreground">{booking.email}</p>
                    </div>
                    <div>
                      <p className="text-sm text-muted-foreground">Number of Players</p>
                      <div className="flex items-center gap-2">
                        <Users className="w-4 h-4 text-primary" />
                        <span className="font-medium text-foreground">{booking.numberOfPlayers}</span>
                      </div>
                    </div>
                    <div>
                      <p className="text-sm text-muted-foreground">Status</p>
                      <p className="font-medium text-foreground text-sm">{booking.bookingStatus}</p>
                    </div>
                  </div>
                </div>

                {/* Divider */}
                <div className="border-t border-border" />

                {/* Amount */}
                <div className="flex items-center justify-between p-4 rounded-lg bg-primary/5 border border-primary/20">
                  <span className="font-medium text-foreground">Amount Paid</span>
                  <div className="flex items-center gap-1">
                    <IndianRupee className="w-5 h-5 text-primary" />
                    <span className="text-2xl font-bold text-primary">{booking.totalAmount}</span>
                  </div>
                </div>

                {/* Actions */}
                <div className="flex flex-col sm:flex-row gap-3">
                  <Button variant="outline" className="flex-1 gap-2">
                    <Download className="w-4 h-4" />
                    Download Receipt
                  </Button>
                  <Link to="/my-bookings" className="flex-1">
                    <Button variant="outline" className="w-full gap-2">
                      <Ticket className="w-4 h-4" />
                      View My Bookings
                    </Button>
                  </Link>
                </div>

                <Link to="/">
                  <Button variant="hero" size="lg" className="w-full gap-2">
                    Book Another Match
                    <ArrowRight className="w-4 h-4" />
                  </Button>
                </Link>
              </div>
            </div>

            {/* Info Note */}
            <p className="text-center text-sm text-muted-foreground mt-6">
              A confirmation email has been sent to your email address.
            </p>
          </div>
        </div>
      </main>

      <Footer />
    </div>
  );
};

export default BookingSuccess;

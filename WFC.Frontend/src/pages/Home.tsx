import { useState, useEffect } from 'react';
import { Trophy, Calendar, Users, Zap, ArrowRight, Loader2 } from 'lucide-react';
import { Button } from '@/components/ui/button';
import Navbar from '@/components/layout/Navbar';
import Footer from '@/components/layout/Footer';
import MatchCard from '@/components/match/MatchCard';
import { Match } from '@/types';
import { Link } from 'react-router-dom';
import { getUpcomingMatches } from '@/services/api';
import { toast } from 'sonner';

const Home = () => {
  const [matches, setMatches] = useState<Match[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchMatches = async () => {
      setIsLoading(true);
      try {
        const data = await getUpcomingMatches();
        setMatches(data);
      } catch (error) {
        console.error('Failed to fetch matches:', error);
        toast.error('Failed to load matches');
      } finally {
        setIsLoading(false);
      }
    };
    fetchMatches();
  }, []);

  const features = [
    {
      icon: Calendar,
      title: 'Easy Booking',
      description: 'Book your slot in seconds with our streamlined process',
    },
    {
      icon: Users,
      title: 'Join the Community',
      description: 'Play with passionate footballers from your area',
    },
    {
      icon: Zap,
      title: 'Instant Confirmation',
      description: 'Get immediate booking confirmation via email',
    },
  ];

  return (
    <div className="min-h-screen bg-background">
      <Navbar />

      {/* Hero Section */}
      <section className="relative pt-24 pb-16 lg:pt-32 lg:pb-24 overflow-hidden">
        {/* Background gradient */}
        <div className="absolute inset-0 bg-gradient-to-br from-secondary via-secondary/95 to-primary/20" />
        <div className="absolute inset-0 bg-[radial-gradient(ellipse_at_top_right,_var(--tw-gradient-stops))] from-primary/20 via-transparent to-transparent" />
        
        {/* Decorative elements */}
        <div className="absolute top-20 right-10 w-72 h-72 bg-primary/10 rounded-full blur-3xl animate-float" />
        <div className="absolute bottom-10 left-10 w-96 h-96 bg-accent/10 rounded-full blur-3xl animate-float" style={{ animationDelay: '2s' }} />

        <div className="container mx-auto px-4 relative z-10">
          <div className="max-w-3xl mx-auto text-center">
            <div className="inline-flex items-center gap-2 px-4 py-2 rounded-full bg-primary/10 border border-primary/20 mb-6 animate-fade-in">
              <Trophy className="w-4 h-4 text-primary" />
              <span className="text-sm font-medium text-primary">WFC Football Club</span>
            </div>

            <h1 className="text-4xl lg:text-6xl font-extrabold text-secondary-foreground mb-6 opacity-0 animate-slide-up" style={{ animationDelay: '100ms', animationFillMode: 'forwards' }}>
              Book Your Spot on the
              <span className="block text-gradient mt-2">Football Field</span>
            </h1>

            <p className="text-lg text-secondary-foreground/70 mb-8 max-w-2xl mx-auto opacity-0 animate-slide-up" style={{ animationDelay: '200ms', animationFillMode: 'forwards' }}>
              Join the most exciting football matches in your city. Easy booking, great venues, and amazing players waiting for you.
            </p>

            <div className="flex flex-col sm:flex-row items-center justify-center gap-4 opacity-0 animate-slide-up" style={{ animationDelay: '300ms', animationFillMode: 'forwards' }}>
              <a href="#matches">
                <Button variant="hero" size="xl" className="gap-2">
                  View Matches
                  <ArrowRight className="w-5 h-5" />
                </Button>
              </a>
              <Link to="/my-bookings">
                <Button variant="hero-outline" size="xl">
                  My Bookings
                </Button>
              </Link>
            </div>
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="py-16 bg-muted/30">
        <div className="container mx-auto px-4">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
            {features.map((feature, index) => (
              <div
                key={feature.title}
                className="flex items-start gap-4 p-6 rounded-xl bg-card border border-border/50 opacity-0 animate-fade-in"
                style={{ animationDelay: `${index * 100}ms`, animationFillMode: 'forwards' }}
              >
                <div className="w-12 h-12 rounded-xl bg-primary/10 flex items-center justify-center shrink-0">
                  <feature.icon className="w-6 h-6 text-primary" />
                </div>
                <div>
                  <h3 className="font-semibold text-foreground mb-1">{feature.title}</h3>
                  <p className="text-sm text-muted-foreground">{feature.description}</p>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Matches Section */}
      <section id="matches" className="py-16 lg:py-24">
        <div className="container mx-auto px-4">
          <div className="text-center mb-12">
            <h2 className="text-3xl lg:text-4xl font-bold text-foreground mb-4">
              Upcoming Matches
            </h2>
            <p className="text-muted-foreground max-w-2xl mx-auto">
              Find the perfect match for your schedule. Book early to secure your spot!
            </p>
          </div>

          {isLoading ? (
            <div className="flex items-center justify-center py-20">
              <Loader2 className="w-10 h-10 text-primary animate-spin" />
            </div>
          ) : matches.length === 0 ? (
            <div className="text-center py-20">
              <Calendar className="w-16 h-16 mx-auto mb-4 text-muted-foreground/30" />
              <h3 className="text-xl font-semibold text-foreground mb-2">No Upcoming Matches</h3>
              <p className="text-muted-foreground">Check back later for new matches!</p>
            </div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {matches.map((match, index) => (
                <MatchCard key={match.matchId} match={match} index={index} />
              ))}
            </div>
          )}
        </div>
      </section>

      {/* CTA Section */}
      <section className="py-16 bg-secondary">
        <div className="container mx-auto px-4 text-center">
          <h2 className="text-2xl lg:text-3xl font-bold text-secondary-foreground mb-4">
            Ready to Play?
          </h2>
          <p className="text-secondary-foreground/70 mb-8 max-w-xl mx-auto">
            Don't miss out on the action. Book your slot now and experience the thrill of the game!
          </p>
          <a href="#matches">
            <Button variant="hero" size="xl" className="gap-2">
              Book Now
              <ArrowRight className="w-5 h-5" />
            </Button>
          </a>
        </div>
      </section>

      <Footer />
    </div>
  );
};

export default Home;

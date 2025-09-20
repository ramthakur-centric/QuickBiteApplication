// QuickBite API Custom Swagger UI JavaScript

(function() {
    'use strict';
    
    // Wait for Swagger UI to load
    window.addEventListener('load', function() {
        setTimeout(function() {
            initializeCustomFeatures();
        }, 1000);
    });
    
    function initializeCustomFeatures() {
        // Add custom header with QuickBite branding
        addCustomHeader();
        
        // Add copy buttons for code examples
        addCopyButtons();
        
        // Add keyboard shortcuts
        addKeyboardShortcuts();
        
        // Add performance metrics display
        addPerformanceMetrics();
        
        // Add custom footer
        addCustomFooter();
        
        // Initialize tooltips
        initializeTooltips();
    }
    
    function addCustomHeader() {
        const infoSection = document.querySelector('.swagger-ui .info');
        if (infoSection && !document.querySelector('.quickbite-header')) {
            const header = document.createElement('div');
            header.className = 'quickbite-header';
            header.innerHTML = `
                <div style="text-align: center; padding: 20px; background: linear-gradient(135deg, #2c3e50, #3498db); color: white; border-radius: 10px; margin-bottom: 20px;">
                    <h1 style="margin: 0; font-size: 2.5em; text-shadow: 2px 2px 4px rgba(0,0,0,0.3);">🍔 QuickBite API</h1>
                    <p style="margin: 10px 0 0 0; font-size: 1.2em; opacity: 0.9;">Delicious APIs for Restaurant Management</p>
                    <div style="margin-top: 15px;">
                        <span style="background: rgba(255,255,255,0.2); padding: 5px 10px; border-radius: 15px; margin: 0 5px; font-size: 0.9em;">🔧 .NET 8</span>
                        <span style="background: rgba(255,255,255,0.2); padding: 5px 10px; border-radius: 15px; margin: 0 5px; font-size: 0.9em;">🗄️ SQLite</span>
                        <span style="background: rgba(255,255,255,0.2); padding: 5px 10px; border-radius: 15px; margin: 0 5px; font-size: 0.9em;">✅ TDD</span>
                        <span style="background: rgba(255,255,255,0.2); padding: 5px 10px; border-radius: 15px; margin: 0 5px; font-size: 0.9em;">🏗️ SOLID</span>
                    </div>
                </div>
            `;
            infoSection.parentNode.insertBefore(header, infoSection);
        }
    }
    
    function addCopyButtons() {
        // Add copy buttons to code blocks
        const codeBlocks = document.querySelectorAll('.swagger-ui .highlight-code pre');
        codeBlocks.forEach(function(codeBlock) {
            if (!codeBlock.querySelector('.copy-button')) {
                const copyButton = document.createElement('button');
                copyButton.className = 'copy-button';
                copyButton.innerHTML = '📋 Copy';
                copyButton.style.cssText = `
                    position: absolute;
                    top: 5px;
                    right: 5px;
                    background: #3498db;
                    color: white;
                    border: none;
                    padding: 5px 10px;
                    border-radius: 3px;
                    cursor: pointer;
                    font-size: 12px;
                    z-index: 1000;
                `;
                
                copyButton.addEventListener('click', function() {
                    const textArea = document.createElement('textarea');
                    textArea.value = codeBlock.textContent;
                    document.body.appendChild(textArea);
                    textArea.select();
                    document.execCommand('copy');
                    document.body.removeChild(textArea);
                    
                    copyButton.innerHTML = '✅ Copied!';
                    setTimeout(function() {
                        copyButton.innerHTML = '📋 Copy';
                    }, 2000);
                });
                
                codeBlock.style.position = 'relative';
                codeBlock.appendChild(copyButton);
            }
        });
    }
    
    function addKeyboardShortcuts() {
        document.addEventListener('keydown', function(e) {
            // Ctrl/Cmd + / to focus search
            if ((e.ctrlKey || e.metaKey) && e.key === '/') {
                e.preventDefault();
                const searchInput = document.querySelector('.swagger-ui .filter input');
                if (searchInput) {
                    searchInput.focus();
                }
            }
            
            // Escape to clear search
            if (e.key === 'Escape') {
                const searchInput = document.querySelector('.swagger-ui .filter input');
                if (searchInput && searchInput === document.activeElement) {
                    searchInput.value = '';
                    searchInput.dispatchEvent(new Event('input', { bubbles: true }));
                }
            }
        });
        
        // Add keyboard shortcuts help
        if (!document.querySelector('.keyboard-shortcuts')) {
            const shortcutsDiv = document.createElement('div');
            shortcutsDiv.className = 'keyboard-shortcuts';
            shortcutsDiv.innerHTML = `
                <div style="position: fixed; bottom: 20px; right: 20px; background: #2c3e50; color: white; padding: 10px; border-radius: 5px; font-size: 12px; z-index: 1000; opacity: 0.8;">
                    <strong>Keyboard Shortcuts:</strong><br>
                    Ctrl+/ : Focus search<br>
                    Esc : Clear search
                </div>
            `;
            document.body.appendChild(shortcutsDiv);
        }
    }
    
    function addPerformanceMetrics() {
        // Add performance timing display
        const performanceDiv = document.createElement('div');
        performanceDiv.id = 'performance-metrics';
        performanceDiv.style.cssText = `
            position: fixed;
            top: 10px;
            right: 10px;
            background: rgba(0,0,0,0.8);
            color: white;
            padding: 10px;
            border-radius: 5px;
            font-size: 12px;
            z-index: 1000;
            max-width: 200px;
        `;
        
        if (window.performance && window.performance.timing) {
            const loadTime = window.performance.timing.loadEventEnd - window.performance.timing.navigationStart;
            performanceDiv.innerHTML = `
                <strong>Page Performance:</strong><br>
                Load time: ${loadTime}ms<br>
                <span style="color: #27ae60;">Ready for testing! 🚀</span>
            `;
        } else {
            performanceDiv.innerHTML = `
                <strong>QuickBite API Status:</strong><br>
                <span style="color: #27ae60;">Ready for testing! 🚀</span>
            `;
        }
        
        document.body.appendChild(performanceDiv);
        
        // Auto-hide after 5 seconds
        setTimeout(function() {
            if (performanceDiv.parentNode) {
                performanceDiv.style.opacity = '0.3';
            }
        }, 5000);
    }
    
    function addCustomFooter() {
        // Add custom footer with additional information
        const wrapper = document.querySelector('.swagger-ui .wrapper');
        if (wrapper && !document.querySelector('.quickbite-footer')) {
            const footer = document.createElement('div');
            footer.className = 'quickbite-footer';
            footer.innerHTML = `
                <div style="text-align: center; padding: 30px; background: #f8f9fa; border-top: 3px solid #e74c3c; margin-top: 40px;">
                    <h3 style="color: #2c3e50; margin-bottom: 15px;">🍴 QuickBite API Documentation</h3>
                    <p style="color: #7f8c8d; margin-bottom: 15px;">
                        Built with ❤️ using Test-Driven Development principles<br>
                        Following SOLID architecture and RESTful best practices
                    </p>
                    <div style="margin-bottom: 15px;">
                        <span style="background: #27ae60; color: white; padding: 5px 10px; border-radius: 15px; margin: 0 5px; font-size: 0.8em;">📊 Comprehensive Testing</span>
                        <span style="background: #3498db; color: white; padding: 5px 10px; border-radius: 15px; margin: 0 5px; font-size: 0.8em;">🔒 Input Validation</span>
                        <span style="background: #9b59b6; color: white; padding: 5px 10px; border-radius: 15px; margin: 0 5px; font-size: 0.8em;">📝 Auto Documentation</span>
                    </div>
                    <p style="color: #95a5a6; font-size: 0.9em;">
                        © 2025 QuickBite API | Version 1.0.0 | 
                        <a href="https://github.com/quickbite/api" style="color: #3498db;">GitHub Repository</a>
                    </p>
                </div>
            `;
            wrapper.appendChild(footer);
        }
    }
    
    function initializeTooltips() {
        // Add tooltips for better UX
        const style = document.createElement('style');
        style.textContent = `
            .quickbite-tooltip {
                position: relative;
                cursor: help;
            }
            
            .quickbite-tooltip:hover::after {
                content: attr(data-tooltip);
                position: absolute;
                bottom: 100%;
                left: 50%;
                transform: translateX(-50%);
                background: #2c3e50;
                color: white;
                padding: 5px 10px;
                border-radius: 5px;
                white-space: nowrap;
                z-index: 1001;
                font-size: 12px;
                box-shadow: 0 2px 5px rgba(0,0,0,0.2);
            }
        `;
        document.head.appendChild(style);
    }
    
    // Add animation for smooth interactions
    const animationStyle = document.createElement('style');
    animationStyle.textContent = `
        .swagger-ui .opblock {
            transition: all 0.3s ease;
        }
        
        .swagger-ui .opblock:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
        }
        
        .swagger-ui .btn {
            transition: all 0.2s ease;
        }
        
        .swagger-ui .btn:hover {
            transform: translateY(-1px);
        }
    `;
    document.head.appendChild(animationStyle);
    
})();